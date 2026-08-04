using AuthService.Application.DTOs;
using MediatR;

namespace AuthService.Application.UseCases.Queries
{
    public record GetUsuariosQuery : IRequest<IEnumerable<UsuarioDto>>;
}
