using BulkLoadService.Domain.Entities;
using BulkLoadService.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;

namespace BulkLoadService.Infrastructure.Messaging
{
    public class RabbitMQBulkConsumer : IRabbitMQBulkConsumer, IDisposable
    {
        private readonly IConnection _connection;
        private readonly IModel _channel;
        private readonly ILogger<RabbitMQBulkConsumer> _logger;

        public RabbitMQBulkConsumer(IConfiguration config, ILogger<RabbitMQBulkConsumer> logger)
        {
            _logger = logger;
            var factory = new ConnectionFactory
            {
                HostName = config["RabbitMQ:Host"] ?? "rabbitmq",
                UserName = config["RabbitMQ:User"] ?? "casino",
                Password = config["RabbitMQ:Password"] ?? "casino123",
                DispatchConsumersAsync = true
            };

            (_connection, _channel) = RabbitMQConnector.Connect(factory, logger, nameof(RabbitMQBulkConsumer));
            _channel.QueueDeclare("carga_masiva", durable: true, exclusive: false, autoDelete: false);
            _channel.BasicQos(0, 1, false);
        }

        public void StartConsuming(Func<CargaMasivaMensaje, Task> handler)
        {
            var consumer = new AsyncEventingBasicConsumer(_channel);
            consumer.Received += async (_, ea) =>
            {
                try
                {
                    var body = Encoding.UTF8.GetString(ea.Body.ToArray());
                    var msg = JsonSerializer.Deserialize<CargaMasivaMensaje>(body,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
                    await handler(msg);
                    _channel.BasicAck(ea.DeliveryTag, false);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing message, NACKing.");
                    _channel.BasicNack(ea.DeliveryTag, false, requeue: false);
                }
            };
            _channel.BasicConsume("carga_masiva", autoAck: false, consumer: consumer);
        }

        public void Dispose() { _channel?.Close(); _connection?.Close(); }
    }
}
