using BulkLoadService.Domain.Entities;

namespace BulkLoadService.Domain.Interfaces
{
    public interface IRabbitMQBulkConsumer
    {
        void StartConsuming(Func<CargaMasivaMensaje, Task> handler);
    }
}
