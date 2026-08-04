namespace NotificationService.API.Domain.Interfaces
{
    public interface INotificationRepository
    {
        Task UpdateEstadoNotificadoAsync(int cargaId);
    }
}
