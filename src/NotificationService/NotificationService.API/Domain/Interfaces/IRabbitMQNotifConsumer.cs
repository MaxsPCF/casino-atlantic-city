namespace NotificationService.API.Domain.Interfaces
{
    public interface IRabbitMQNotifConsumer
    {
        void StartConsuming(Func<NotificacionMensaje, Task> handler);
    }
}
