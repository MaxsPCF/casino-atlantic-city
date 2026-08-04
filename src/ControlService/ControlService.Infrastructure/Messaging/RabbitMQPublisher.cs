using ControlService.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

namespace ControlService.Infrastructure.Messaging
{
    public class RabbitMQPublisher : IRabbitMQPublisher, IDisposable
    {
        private readonly IConnection _connection;
        private readonly IModel _channel;
        private readonly ILogger<RabbitMQPublisher> _logger;

        public RabbitMQPublisher(IConfiguration config, ILogger<RabbitMQPublisher> logger)
        {
            _logger = logger;
            var factory = new ConnectionFactory
            {
                HostName = config["RabbitMQ:Host"] ?? "rabbitmq",
                UserName = config["RabbitMQ:User"] ?? "casino",
                Password = config["RabbitMQ:Password"] ?? "casino123",
                DispatchConsumersAsync = true
            };

            (_connection, _channel) = RabbitMQConnector.Connect(factory, logger, nameof(RabbitMQPublisher));
            _channel.QueueDeclare("carga_masiva", durable: true, exclusive: false, autoDelete: false);
            _channel.QueueDeclare("notificaciones", durable: true, exclusive: false, autoDelete: false);
        }

        public void Publish<T>(string queue, T message)
        {
            var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(message));
            var props = _channel.CreateBasicProperties();
            props.Persistent = true;
            props.ContentType = "application/json";
            _channel.BasicPublish("", queue, props, body);
            _logger.LogInformation("Published to queue {Queue}", queue);
        }

        public void Dispose() { _channel?.Close(); _connection?.Close(); }
    }
}
