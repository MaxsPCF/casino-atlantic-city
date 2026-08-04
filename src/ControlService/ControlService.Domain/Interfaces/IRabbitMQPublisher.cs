namespace ControlService.Domain.Interfaces
{
    public interface IRabbitMQPublisher
    {
        void Publish<T>(string queue, T message);
    }
}
