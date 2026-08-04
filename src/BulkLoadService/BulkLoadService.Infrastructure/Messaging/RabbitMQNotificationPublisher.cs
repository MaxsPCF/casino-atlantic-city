using BulkLoadService.Domain.Entities;
using BulkLoadService.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

namespace BulkLoadService.Infrastructure.Messaging
{
    public class RabbitMQNotificationPublisher : IRabbitMQNotificationPublisher, IDisposable
    {
        private readonly IConnection _connection;
        private readonly IModel _channel;

        public RabbitMQNotificationPublisher(IConfiguration config,
            ILogger<RabbitMQNotificationPublisher> logger)
        {
            var factory = new ConnectionFactory
            {
                HostName = config["RabbitMQ:Host"] ?? "rabbitmq",
                UserName = config["RabbitMQ:User"] ?? "casino",
                Password = config["RabbitMQ:Password"] ?? "casino123",
                DispatchConsumersAsync = true
            };

            (_connection, _channel) = RabbitMQConnector.Connect(factory, logger, nameof(RabbitMQNotificationPublisher));
            _channel.QueueDeclare("notificaciones", durable: true, exclusive: false, autoDelete: false);
        }

        public void Publish(NotificacionMensaje message)
        {
            var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(message));
            var props = _channel.CreateBasicProperties();
            props.Persistent = true;
            _channel.BasicPublish("", "notificaciones", props, body);
        }

        public void Dispose() { _channel?.Close(); _connection?.Close(); }
    }
}
