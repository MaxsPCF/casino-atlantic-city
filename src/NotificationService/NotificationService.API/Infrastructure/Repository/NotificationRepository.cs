using Dapper;
using NotificationService.API.Domain.Interfaces;
using NotificationService.API.Infrastructure.Data;

namespace NotificationService.API.Infrastructure.Repository
{
    public class NotificationRepository : INotificationRepository
    {
        private readonly NotifDbFactory _factory;
        public NotificationRepository(NotifDbFactory factory) => _factory = factory;

        public async Task UpdateEstadoNotificadoAsync(int cargaId)
        {
            using var conn = _factory.CreateConnection();
            await conn.ExecuteAsync("EXEC sp_ActualizarEstadoCarga @Id, @Estado",
                new { Id = cargaId, Estado = "Notificado" });
        }
    }
}
