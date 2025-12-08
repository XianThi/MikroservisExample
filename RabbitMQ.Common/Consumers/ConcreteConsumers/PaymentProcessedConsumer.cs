using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Common.Configuration;
using RabbitMQ.Common.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RabbitMQ.Common.Consumers.ConcreteConsumers
{
    public class PaymentProcessedConsumer : EventConsumer<PaymentProcessedEvent>
    {
        public PaymentProcessedConsumer(
            IServiceProvider serviceProvider,
            IOptions<RabbitMQSettings> settings,
            ILogger<PaymentProcessedConsumer> logger)
            : base(serviceProvider, settings, logger)
        {
        }

        protected override string QueueName => "payment.processed.queue";
        protected override string ExchangeName => ExchangeNames.PaymentExchange;
        protected override string RoutingKey => RoutingKeys.PaymentCompleted;
        protected override string ExchangeType => RabbitMQ.Client.ExchangeType.Direct.ToString().ToLower();

        protected override async Task ProcessEventAsync(
            PaymentProcessedEvent @event,
            IServiceProvider serviceProvider)
        {
            var handler = serviceProvider.GetService<IEventHandler<PaymentProcessedEvent>>();

            if (handler != null)
            {
                await handler.HandleAsync(@event);
            }
            else
            {
                //_logger.LogWarning(
                //    "No handler found for PaymentProcessedEvent. OrderId: {OrderId}",
                //    @event.OrderId);
            }
        }
    }
}
