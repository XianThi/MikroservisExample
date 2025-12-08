using RabbitMQ.Client;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using RabbitMQ.Common.Configuration;
using Microsoft.Extensions.Logging;
using RabbitMQ.Common.Events;

namespace RabbitMQ.Common.Publishers
{
    public class RabbitMQEventPublisher : IEventPublisher, IDisposable
    {
        private readonly IConnection _connection;
        private readonly IModel _channel;
        private readonly RabbitMQSettings _settings;
        private readonly ILogger<RabbitMQEventPublisher> _logger;

        private bool _disposed;

        public RabbitMQEventPublisher(
            IOptions<RabbitMQSettings> settings,
            ILogger<RabbitMQEventPublisher> logger)
        {
            _settings = settings.Value;
            _logger = logger;

            var factory = new ConnectionFactory
            {
                HostName = _settings.Host,
                Port = _settings.Port,
                UserName = _settings.Username,
                Password = _settings.Password,
                VirtualHost = _settings.VirtualHost
            };

            _connection = factory.CreateConnection();
            _channel = _connection.CreateModel();

            ConfigureExchanges();
            _logger.LogInformation("RabbitMQ Publisher initialized");
        }

        private void ConfigureExchanges()
        {
            // Ana exchange'leri declare et
            _channel.ExchangeDeclare(
                exchange: ExchangeNames.OrderExchange,
                type: ExchangeType.Direct,
                durable: _settings.DurableQueues);

            _channel.ExchangeDeclare(
                exchange: ExchangeNames.PaymentExchange,
                type: ExchangeType.Direct,
                durable: _settings.DurableQueues);
            _channel.ExchangeDeclare(  // EKSİK OLANI EKLEYİN
                exchange: ExchangeNames.ProductExchange,
                type: ExchangeType.Direct,
                durable: _settings.DurableQueues);

            // Dead letter exchange
            _channel.ExchangeDeclare(
                exchange: ExchangeNames.DeadLetterExchange,
                type: ExchangeType.Fanout,
                durable: true);

            _channel.QueueDeclare(
                queue: QueueNames.DeadLetter,
                durable: true,
                exclusive: false,
                autoDelete: false);

            _channel.QueueBind(
                queue: QueueNames.DeadLetter,
                exchange: ExchangeNames.DeadLetterExchange,
                routingKey: string.Empty);
        }

        public async Task PublishAsync<TEvent>(TEvent @event, string exchange, string routingKey)
            where TEvent : BaseEvent
        {
            await PublishAsync(@event, exchange, routingKey, null);
        }

        public async Task PublishAsync<TEvent>(TEvent @event, string exchange, string routingKey,
            IDictionary<string, object> headers)
            where TEvent : BaseEvent
        {
            var retryCount = 0;

            while (retryCount < _settings.RetryCount)
            {
                try
                {
                    var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(@event));
                    var properties = _channel.CreateBasicProperties();
                    properties.Persistent = _settings.PersistentMessages;
                    properties.MessageId = @event.EventId.ToString();
                    properties.Timestamp = new AmqpTimestamp(
                        new DateTimeOffset(@event.CreationDate).ToUnixTimeSeconds());

                    if (headers != null)
                    {
                        properties.Headers = headers;
                    }

                    _channel.BasicPublish(
                        exchange: exchange,
                        routingKey: routingKey,
                        basicProperties: properties,
                        body: body);

                    _logger.LogInformation(
                        "Event published: {EventType} with ID: {EventId} to {Exchange}/{RoutingKey}",
                        typeof(TEvent).Name, @event.EventId, exchange, routingKey);

                    return;
                }
                catch (Exception ex)
                {
                    retryCount++;
                    _logger.LogWarning(ex,
                        "Failed to publish event (Attempt {RetryCount}/{MaxRetries})",
                        retryCount, _settings.RetryCount);

                    if (retryCount >= _settings.RetryCount)
                    {
                        _logger.LogError(ex,
                            "Failed to publish event after {RetryCount} attempts",
                            _settings.RetryCount);
                        throw;
                    }

                    await Task.Delay(_settings.RetryIntervalMs);
                }
            }
        }

        public void Dispose()
        {
            if (_disposed) return;

            _channel?.Close();
            _channel?.Dispose();

            _connection?.Close();
            _connection?.Dispose();

            _disposed = true;
            _logger.LogInformation("RabbitMQ Publisher disposed");
        }
    }
}
