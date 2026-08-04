using AuthService.Domain.Entities;
using AuthService.Domain.Interfaces;
using Dapper;

namespace AuthService.Infrastructure.Repositories
{
    public class RefreshTokenRepository : IRefreshTokenRepository
    {
        private readonly AuthService.Infrastructure.Data.DbConnectionFactory _factory;
        public RefreshTokenRepository(AuthService.Infrastructure.Data.DbConnectionFactory factory)
            => _factory = factory;

        public async Task SaveAsync(int usuarioId, string token, DateTime expiration)
        {
            using var conn = _factory.CreateConnection();
            await conn.ExecuteAsync(
                "INSERT INTO RefreshTokens (UsuarioId, Token, FechaExpiracion) VALUES (@UsuarioId, @Token, @FechaExpiracion)",
                new { UsuarioId = usuarioId, Token = token, FechaExpiracion = expiration });
        }

        public async Task<RefreshToken?> GetAsync(string token)
        {
            using var conn = _factory.CreateConnection();
            return await conn.QueryFirstOrDefaultAsync<RefreshToken>(
                "SELECT * FROM RefreshTokens WHERE Token = @Token",
                new { Token = token });
        }

        public async Task RevokeAsync(string token)
        {
            using var conn = _factory.CreateConnection();
            await conn.ExecuteAsync(
                "UPDATE RefreshTokens SET Revocado = 1 WHERE Token = @Token",
                new { Token = token });
        }
    }
}
