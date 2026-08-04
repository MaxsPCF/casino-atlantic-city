using NotificationService.API.Domain;
using NotificationService.API.Domain.Interfaces;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;

namespace NotificationService.API.Infrastructure.Messaging
{
    public class RabbitMQNotifConsumer : IRabbitMQNotifConsumer, IDisposable
    {
        private readonly IConnection _connection;
        private readonly IModel _channel;
        private readonly ILogger<RabbitMQNotifConsumer> _logger;

        public RabbitMQNotifConsumer(IConfiguration config, ILogger<RabbitMQNotifConsumer> logger)
        {
            _logger = logger;
            var factory = new ConnectionFactory
            {
                HostName = config["RabbitMQ:Host"] ?? "rabbitmq",
                UserName = config["RabbitMQ:User"] ?? "casino",
                Password = config["RabbitMQ:Password"] ?? "casino123",
                DispatchConsumersAsync = true
            };

            (_connection, _channel) = RabbitMQConnector.Connect(factory, logger, nameof(RabbitMQNotifConsumer));
            _channel.QueueDeclare("notificaciones", durable: true, exclusive: false, autoDelete: false);
        }

        public void StartConsuming(Func<NotificacionMensaje, Task> handler)
        {
            var consumer = new AsyncEventingBasicConsumer(_channel);
            consumer.Received += async (_, ea) =>
            {
                try
                {
                    var body = Encoding.UTF8.GetString(ea.Body.ToArray());
                    var msg = JsonSerializer.Deserialize<NotificacionMensaje>(body,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
                    await handler(msg);
                    _channel.BasicAck(ea.DeliveryTag, false);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing notification message.");
                    _channel.BasicNack(ea.DeliveryTag, false, requeue: false);
                }
            };
            _channel.BasicConsume("notificaciones", autoAck: false, consumer: consumer);
        }

        public void Dispose() { _channel?.Close(); _connection?.Close(); }
    }
}
