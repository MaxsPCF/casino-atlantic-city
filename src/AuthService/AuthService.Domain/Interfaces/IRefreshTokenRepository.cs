using AuthService.Domain.Entities;

namespace AuthService.Domain.Interfaces
{
    public interface IRefreshTokenRepository
    {
        Task SaveAsync(int usuarioId, string token, DateTime expiration);
        Task<RefreshToken?> GetAsync(string token);
        Task RevokeAsync(string token);
    }
}
