using AuthService.Application.DTOs;
using AuthService.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Configuration;
using System.Security.Cryptography;
using BCryptNet = BCrypt.Net.BCrypt;
using AuthService.Application.Security;

namespace AuthService.Application.UseCases.Commands.Handlers
{
    public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthResponse?>
    {
        private readonly IUsuarioRepository _userRepo;
        private readonly IRefreshTokenRepository _refreshRepo;
        private readonly IConfiguration _config;

        public LoginCommandHandler(IUsuarioRepository userRepo, IRefreshTokenRepository refreshRepo, IConfiguration config)
        {
            _userRepo = userRepo; _refreshRepo = refreshRepo; _config = config;
        }

        public async Task<AuthResponse?> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepo.GetByEmailAsync(request.Email);
            if (user is null || !BCryptNet.Verify(request.Password, user.PasswordHash))
                return null;

            var accessToken = JwtHelper.GenerateJwt(user, _config);
            var refreshToken = GenerateRefreshToken();
            await _refreshRepo.SaveAsync(user.Id, refreshToken, DateTime.UtcNow.AddDays(7));

            return new AuthResponse(accessToken, refreshToken, user.Nombre, user.Email, user.Rol);
        }

        private static string GenerateRefreshToken()
        {
            var bytes = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(bytes);
            return Convert.ToBase64String(bytes);
        }
    }

    public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, AuthResponse?>
    {
        private readonly IRefreshTokenRepository _refreshRepo;
        private readonly IUsuarioRepository _userRepo;
        private readonly IConfiguration _config;

        public RefreshTokenCommandHandler(IRefreshTokenRepository refreshRepo, IUsuarioRepository userRepo, IConfiguration config)
        {
            _refreshRepo = refreshRepo; _userRepo = userRepo; _config = config;
        }

        public async Task<AuthResponse?> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
        {
            var stored = await _refreshRepo.GetAsync(request.RefreshToken);
            if (stored is null || stored.Revocado || stored.FechaExpiracion < DateTime.UtcNow)
                return null;

            var user = await _userRepo.GetByIdAsync(stored.UsuarioId);
            if (user is null) return null;

            await _refreshRepo.RevokeAsync(request.RefreshToken);

            var bytes = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(bytes);
            var newRefresh = Convert.ToBase64String(bytes);

            await _refreshRepo.SaveAsync(user.Id, newRefresh, DateTime.UtcNow.AddDays(7));
            return new AuthResponse(JwtHelper.GenerateJwt(user, _config), newRefresh, user.Nombre, user.Email, user.Rol);
        }
    }

    public class RevokeTokenCommandHandler : IRequestHandler<RevokeTokenCommand, Unit>
    {
        private readonly IRefreshTokenRepository _refreshRepo;
        public RevokeTokenCommandHandler(IRefreshTokenRepository refreshRepo) => _refreshRepo = refreshRepo;

        public async Task<Unit> Handle(RevokeTokenCommand request, CancellationToken cancellationToken)
        {
            await _refreshRepo.RevokeAsync(request.RefreshToken);
            return Unit.Value;
        }
    }
}
