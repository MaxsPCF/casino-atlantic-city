using ControlService.Application.DTOs;
using MediatR;

namespace ControlService.Application.UseCases.Queries
{
    public record GetHistorialQuery(int UsuarioId) : IRequest<IEnumerable<CargaDto>>;
    public record GetCargaDetalleQuery(int Id) : IRequest<CargaDto?>;
    public record GetDatosProcesadosQuery(int CargaId, int Page, int Size) : IRequest<DatosProcesadosResponse>;
}
