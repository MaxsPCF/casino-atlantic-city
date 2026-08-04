using BulkLoadService.Domain.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace BulkLoadService.Application.Handlers
{
    public class BulkLoadWorker : BackgroundService
    {
        private readonly IRabbitMQBulkConsumer _consumer;
        private readonly IServiceProvider _sp;
        private readonly ILogger<BulkLoadWorker> _logger;

        public BulkLoadWorker(IRabbitMQBulkConsumer consumer, IServiceProvider sp, ILogger<BulkLoadWorker> logger)
        {
            _consumer = consumer;
            _sp = sp;
            _logger = logger;
        }

        protected override Task ExecuteAsync(CancellationToken ct)
        {
            _logger.LogInformation("BulkLoadWorker started, listening on carga_masiva queue...");
            _consumer.StartConsuming(async msg =>
            {
                using var scope = _sp.CreateScope();
                var handler = scope.ServiceProvider.GetRequiredService<BulkLoadHandler>();
                await handler.HandleAsync(msg);
            });
            return Task.CompletedTask;
        }
    }

}
