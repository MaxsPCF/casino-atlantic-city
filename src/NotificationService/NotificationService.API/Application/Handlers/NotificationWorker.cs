using NotificationService.API.Domain.Interfaces;

namespace NotificationService.API.Application.Handlers
{
    public class NotificationWorker : BackgroundService
    {
        private readonly IRabbitMQNotifConsumer _consumer;
        private readonly IServiceProvider _sp;
        private readonly ILogger<NotificationWorker> _logger;

        public NotificationWorker(IRabbitMQNotifConsumer consumer, IServiceProvider sp,
            ILogger<NotificationWorker> logger)
        {
            _consumer = consumer; 
            _sp = sp; 
            _logger = logger;
        }

        protected override Task ExecuteAsync(CancellationToken ct)
        {
            _logger.LogInformation("NotificationWorker started..."); _consumer.StartConsuming(async msg =>
            {
                using var scope = _sp.CreateScope();
                var handler = scope.ServiceProvider.GetRequiredService<NotificationHandler>();
                await handler.HandleAsync(msg);
            });
            return Task.CompletedTask;
        }
    }
}
