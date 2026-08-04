using AuthService.Application.DTOs;
using MediatR;

namespace AuthService.Application.UseCases.Commands
{
    public record LoginCommand(string Email, string Password) : IRequest<AuthResponse?>;
    public record RefreshTokenCommand(string RefreshToken) : IRequest<AuthResponse?>;
    public record RevokeTokenCommand(string RefreshToken) : IRequest<Unit>;
}
