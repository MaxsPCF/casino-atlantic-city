using Microsoft.Extensions.Logging;
using RabbitMQ.Client;

namespace BulkLoadService.Infrastructure.Messaging
{
    internal static class RabbitMQConnector
    {
        /// <summary>Connects to RabbitMQ with exponential back-off retry (no Polly required).</summary>
        internal static (IConnection connection, IModel channel) Connect(
            ConnectionFactory factory, ILogger logger, string callerName)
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
