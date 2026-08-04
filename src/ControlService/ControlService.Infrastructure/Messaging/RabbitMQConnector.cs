using Microsoft.Extensions.Logging;
using RabbitMQ.Client;

namespace ControlService.Infrastructure.Messaging
{
    internal static class RabbitMQConnector
    {
        internal static (IConnection connection, IModel channel) Connect(ConnectionFactory factory, ILogger logger, string callerName)
        {
            Exception? lastEx = null;
            for (int attempt = 1; attempt <= 5; attempt++)
            {
                try
                {
                    var conn = factory.CreateConnection();
                    var channel = conn.CreateModel();
                    return (conn, channel);
                }
                catch (Exception ex)
                {
                    lastEx = ex;
                    var delay = TimeSpan.FromSeconds(attempt * 2);
                    logger.LogWarning("[{Caller}] RabbitMQ connect attempt {A}/5 failed. Retrying in {D}s. {Msg}",
                        callerName, attempt, delay.TotalSeconds, ex.Message);
                    Thread.Sleep(delay);
                }
            }
            throw new InvalidOperationException(
                $"[{callerName}] Could not connect to RabbitMQ after 5 attempts.", lastEx);
        }
    }
}
