using ControlService.Application.DTOs;
using ControlService.Domain.Interfaces;
using MediatR;

namespace ControlService.Application.UseCases.Queries.Handlers
{
    public class GetHistorialQueryHandler : IRequestHandler<GetHistorialQuery, IEnumerable<CargaDto>>
    {
        private readonly ICargaArchivoRepository _repo;
        public GetHistorialQueryHandler(ICargaArchivoRepository repo) => _repo = repo;

        public async Task<IEnumerable<CargaDto>> Handle(GetHistorialQuery request, CancellationToken ct)
        {
            var cargas = await _repo.GetByUsuarioAsync(request.UsuarioId);
            return cargas.Select(c => new CargaDto(
                c.Id, c.NombreArchivo, c.Periodo, c.Estado,
                c.TotalRegistros, c.RegistrosOk, c.RegistrosFallidos,
                c.FechaRegistro, c.FechaFin));
        }
    }

    public class GetCargaDetalleQueryHandler : IRequestHandler<GetCargaDetalleQuery, CargaDto?>
    {
        private readonly ICargaArchivoRepository _repo;
        public GetCargaDetalleQueryHandler(ICargaArchivoRepository repo) => _repo = repo;

        public async Task<CargaDto?> Handle(GetCargaDetalleQuery request, CancellationToken ct)
        {
            var c = await _repo.GetByIdAsync(request.Id);
            if (c is null) return null;
            return new CargaDto(
                c.Id, c.NombreArchivo, c.Periodo, c.Estado,
                c.TotalRegistros, c.RegistrosOk, c.RegistrosFallidos,
                c.FechaRegistro, c.FechaFin);
        }
    }

    public class GetDatosProcesadosQueryHandler : IRequestHandler<GetDatosProcesadosQuery, object>
    {
        private readonly ICargaArchivoRepository _repo;
        public GetDatosProcesadosQueryHandler(ICargaArchivoRepository repo) => _repo = repo;

        public async Task<object> Handle(GetDatosProcesadosQuery request, CancellationToken ct)
        {
            // Returns carga detail — datos are queried by BulkLoad service's own endpoint
            var c = await _repo.GetByIdAsync(request.CargaId);
            return new { cargaId = request.CargaId, page = request.Page, size = request.Size };
        }
    }
}
