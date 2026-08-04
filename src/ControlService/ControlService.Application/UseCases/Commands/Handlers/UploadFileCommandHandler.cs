using ControlService.Application.DTOs;
using ControlService.Domain.Constants;
using ControlService.Domain.Entities;
using ControlService.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
namespace ControlService.Application.UseCases.Commands.Handlers
{
    public class UploadFileCommandHandler : IRequestHandler<UploadFileCommand, UploadResponse>
    {
        private readonly ICargaArchivoRepository _repo;
        private readonly IRabbitMQPublisher _publisher;
        private readonly ISeaweedFSService _seaweed;
        private readonly IConfiguration _config;
        private readonly ILogger<UploadFileCommandHandler> _logger;

        public UploadFileCommandHandler(ICargaArchivoRepository repo, IRabbitMQPublisher publisher,
            ISeaweedFSService seaweed, IConfiguration config, ILogger<UploadFileCommandHandler> logger)
        {
            _repo = repo; _publisher = publisher; _seaweed = seaweed;
            _config = config; _logger = logger;
        }

        public async Task<UploadResponse> Handle(UploadFileCommand request, CancellationToken ct)
        {
            // 1. Validaciones
            var maxMb = int.Parse(_config["Upload:MaxFileSizeMB"] ?? "50");
            if (request.File.Length > maxMb * 1024 * 1024)
                throw new ArgumentException($"El archivo supera el límite de {maxMb}MB.");

            var ext = Path.GetExtension(request.File.FileName).ToLowerInvariant();
            if (ext != ".xlsx" && ext != ".xls")
                throw new ArgumentException("Solo se permiten archivos Excel (.xlsx, .xls).");

            // 2. Verificar periodo
            var estadoPeriodo = await _repo.GetEstadoPorPeriodoAsync(request.Periodo);
            if (estadoPeriodo is not null)
            {
                if (estadoPeriodo is EstadoCarga.Cargado or EstadoCarga.Finalizado or EstadoCarga.Notificado)
                {
                    _logger.LogWarning("Period {Periodo} already completed.", request.Periodo);
                    return new UploadResponse(0, EstadoCarga.Rechazado,
                        $"El periodo {request.Periodo} ya fue procesado con estado '{estadoPeriodo}'.");
                }
                if (estadoPeriodo is EstadoCarga.Pendiente or EstadoCarga.EnProceso)
                {
                    _logger.LogWarning("Period {Periodo} is locked.", request.Periodo);
                    return new UploadResponse(0, EstadoCarga.Bloqueado,
                        $"El periodo {request.Periodo} tiene una carga activa con estado '{estadoPeriodo}'.");
                }
            }

            // 3. Subir a SeaweedFS
            string rutaSeaweed;
            using (var stream = request.File.OpenReadStream())
                rutaSeaweed = await _seaweed.UploadAsync(stream, request.File.FileName);

            _logger.LogInformation("File uploaded to SeaweedFS: {Ruta}", rutaSeaweed);

            // 4. Registrar en BD
            var carga = new CargaArchivo
            {
                NombreArchivo = request.File.FileName,
                RutaSeaweed = rutaSeaweed,
                Usuario = request.UsuarioEmail,
                UsuarioId = request.UsuarioId,
                Periodo = request.Periodo,
                Estado = EstadoCarga.Pendiente
            };
            var idCarga = await _repo.CreateAsync(carga);

            // 5. Publicar en RabbitMQ
            _publisher.Publish("carga_masiva",
                new CargaMasivaMensaje(idCarga, rutaSeaweed, request.UsuarioEmail));
            _logger.LogInformation("Published to carga_masiva. IdCarga={Id}", idCarga);

            return new UploadResponse(idCarga, EstadoCarga.Pendiente,
                "Archivo recibido. El procesamiento ha sido encolado.");
        }
    }
}
