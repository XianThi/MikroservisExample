using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using RabbitMQ.Common.Configuration;
using RabbitMQ.Common.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace RabbitMQ.Common.Consumers
{
    public abstract class EventConsumer<TEvent> : BackgroundService, IEventConsumer
        where TEvent : BaseEvent
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly RabbitMQSettings _settings;
        private readonly ILogger<EventConsumer<TEvent>> _logger;

        private IConnection _connection;
        private IModel _channel;
        private string _queueName;
        private AsyncEventingBasicConsumer _consumer;

        protected abstract string QueueName { get; }
        protected abstract string ExchangeName { get; }
        protected abstract string RoutingKey { get; }
        protected abstract string ExchangeType { get; }

        public EventConsumer(
            IServiceProvider serviceProvider,
            IOptions<RabbitMQSettings> settings,
            ILogger<EventConsumer<TEvent>> logger)
        {
            _serviceProvider = serviceProvider;
            _settings = settings.Value;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            InitializeRabbitMQ();
            StartConsuming(QueueName);

            while (!stoppingToken.IsCancellationRequested)
            {
                await Task.Delay(1000, stoppingToken);
            }

            StopConsuming();
        }

        private void InitializeRabbitMQ()
        {
            var factory = new ConnectionFactory
            {
                HostName = _settings.Host,
                Port = _settings.Port,
                UserName = _settings.Username,
                Password = _settings.Password,
                VirtualHost = _settings.VirtualHost,
                DispatchConsumersAsync = true
            };

            _connection = factory.CreateConnection();
            _channel = _connection.CreateModel();

            // Dead letter arguments
            var args = new Dictionary<string, object>
            {
                { "x-dead-letter-exchange", ExchangeNames.DeadLetterExchange },
                { "x-message-ttl", 300000 } // 5 dakika sonra DLQ'ya
            };

            // Exchange ve Queue'yu declare et
             _channel.ExchangeDeclare(
                exchange: ExchangeName,
                type: ExchangeType.ToString().ToLower(),
                durable: _settings.DurableQueues);

             _channel.QueueDeclare(
                queue: QueueName,
                durable: _settings.DurableQueues,
                exclusive: false,
                autoDelete: false,
                arguments: args);

             _channel.QueueBind(
                queue: QueueName,
                exchange: ExchangeName,
                routingKey: RoutingKey);

            _channel.BasicQos(0, 1, false); // Fair dispatch
        }

        public void StartConsuming(string queueName)
        {
            _queueName = queueName;

            _consumer = new AsyncEventingBasicConsumer(_channel);
            _consumer.Received += OnMessageReceived;

            _channel.BasicConsume(
                queue: _queueName,
                autoAck: false,
                consumer: _consumer);

            _logger.LogInformation("Started consuming from queue: {QueueName}", _queueName);
        }

        private async Task OnMessageReceived(object sender, BasicDeliverEventArgs ea)
        {
            try
            {
                var body = ea.Body.ToArray();
                var message = Encoding.UTF8.GetString(body);
                var @event = JsonSerializer.Deserialize<TEvent>(message);

                if (@event == null)
                {
                    _logger.LogError("Failed to deserialize message from queue: {QueueName}", _queueName);
                    _channel.BasicNack(ea.DeliveryTag, false, false);
                    return;
                }

                _logger.LogInformation(
                    "Event received: {EventType} with ID: {EventId}",
                    typeof(TEvent).Name, @event.EventId);

                // Scoped service al
                using var scope = _serviceProvider.CreateScope();

                // Event'i işle
                await ProcessEventAsync(@event, scope.ServiceProvider);

                // Başarılı işlem - mesajı ack et
                _channel.BasicAck(ea.DeliveryTag, false);

                _logger.LogInformation(
                    "Event processed successfully: {EventType} with ID: {EventId}",
                    typeof(TEvent).Name, @event.EventId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error processing message from queue: {QueueName}",
                    _queueName);

                // Hata durumunda mesajı reject et (requeue: false -> DLQ'ya gönder)
                _channel.BasicNack(ea.DeliveryTag, false, false);
            }
        }

        protected abstract Task ProcessEventAsync(TEvent @event, IServiceProvider serviceProvider);

        public void StopConsuming()
        {
            _channel?.Close();
            _channel?.Dispose();

            _connection?.Close();
            _connection?.Dispose();

            _logger.LogInformation("Stopped consuming from queue: {QueueName}", _queueName);
        }
    }
}
