using BulkLoadService.Domain.Entities;
using BulkLoadService.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace BulkLoadService.Application.Handlers
{
    public class BulkLoadHandler
    {
        private readonly IBulkLoadRepository _repo;
        private readonly IExcelProcessor _excel;
        private readonly ISeaweedFSDownloader _seaweed;
        private readonly IRabbitMQNotificationPublisher _notifPublisher;
        private readonly ILogger<BulkLoadHandler> _logger;

        public BulkLoadHandler(IBulkLoadRepository repo, IExcelProcessor excel,
            ISeaweedFSDownloader seaweed, IRabbitMQNotificationPublisher notifPublisher,
            ILogger<BulkLoadHandler> logger)
        {
            _repo = repo;
            _excel = excel;
            _seaweed = seaweed;
            _notifPublisher = notifPublisher;
            _logger = logger;
        }

        public async Task HandleAsync(CargaMasivaMensaje mensaje)
        {
            _logger.LogInformation("Processing IdCarga={Id} for {User}", mensaje.IdCarga, mensaje.Usuario);

            await _repo.UpdateEstadoAsync(mensaje.IdCarga, "En proceso");

            Stream fileStream;
            try
            {
                fileStream = await _seaweed.DownloadAsync(mensaje.RutaArchivo);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error downloading file {Ruta}", mensaje.RutaArchivo);
                await _repo.UpdateEstadoAsync(mensaje.IdCarga, "Rechazado");
                await _repo.InsertarFallidoAsync(mensaje.IdCarga, null, null,
                    $"Error descargando archivo: {ex.Message}", null);
                return;
            }

            List<ExcelRow> rows;
            try
            {
                rows = _excel.Process(fileStream, "").ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error parsing Excel for IdCarga={Id}", mensaje.IdCarga);
                await _repo.UpdateEstadoAsync(mensaje.IdCarga, "Rechazado");
                await _repo.InsertarFallidoAsync(mensaje.IdCarga, null, null,
                    $"Error procesando Excel: {ex.Message}", null);
                return;
            }

            // Verify period duplicate
            if (rows.Count > 0)
            {
                var periodo = rows.First().Periodo;
                if (!string.IsNullOrWhiteSpace(periodo))
                {
                    var estadoPeriodo = await _repo.GetEstadoPorPeriodoAsync(periodo);
                    if (estadoPeriodo is "Cargado" or "Finalizado" or "Notificado")
                    {
                        await _repo.UpdateEstadoAsync(mensaje.IdCarga, "Rechazado");
                        await _repo.InsertarFallidoAsync(mensaje.IdCarga, null, null,
                            $"Periodo {periodo} ya fue procesado con estado '{estadoPeriodo}'", null);
                        return;
                    }
                }
            }

            int ok = 0, fallidos = 0;

            foreach (var row in rows.Where(r => r.EsValida))
            {
                var (insertado, motivo) = await _repo.InsertarDataAsync(mensaje.IdCarga, row);
                if (insertado)
                    ok++;
                else
                {
                    fallidos++;
                    await _repo.InsertarFallidoAsync(mensaje.IdCarga, row.NumeroFila,
                        row.CodigoProducto, motivo, System.Text.Json.JsonSerializer.Serialize(row));
                }
            }

            foreach (var row in rows.Where(r => !r.EsValida))
            {
                fallidos++;
                await _repo.InsertarFallidoAsync(mensaje.IdCarga, row.NumeroFila,
                    row.CodigoProducto, row.MotivoFallo ?? "Validación fallida",
                    System.Text.Json.JsonSerializer.Serialize(row));
            }

            await _repo.UpdateResumenAsync(mensaje.IdCarga, rows.Count, ok, fallidos);
            await _repo.UpdateEstadoAsync(mensaje.IdCarga, "Finalizado");

            _logger.LogInformation("IdCarga={Id} finished. OK={Ok} Fallidos={F}", mensaje.IdCarga, ok, fallidos);

            _notifPublisher.Publish(new NotificacionMensaje
            {
                IdCarga = mensaje.IdCarga,
                Usuario = mensaje.Usuario,
                FechaFin = DateTime.UtcNow,
                TotalRegistros = rows.Count,
                RegistrosOk = ok,
                RegistrosFallidos = fallidos
            });
        }
    }
}
