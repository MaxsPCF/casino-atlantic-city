using BulkLoadService.Domain.Entities;

namespace BulkLoadService.Domain.Interfaces
{
    public interface IRabbitMQNotificationPublisher
    {
        void Publish(NotificacionMensaje message);
    }
}
