using ControlService.Application.DTOs;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace ControlService.Application.UseCases.Commands
{
    public record UploadFileCommand(IFormFile File, string Periodo, int UsuarioId, string UsuarioEmail) : IRequest<UploadResponse>;
}
