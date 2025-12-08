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
    public class RefundProcessedConsumer : EventConsumer<RefundProcessedEvent>
    {
        public RefundProcessedConsumer(
            IServiceProvider serviceProvider,
            IOptions<RabbitMQSettings> settings,
            ILogger<RefundProcessedConsumer> logger)
            : base(serviceProvider, settings, logger)
        {
        }

        protected override string QueueName => "refund.processed.queue";
        protected override string ExchangeName => ExchangeNames.PaymentExchange;
        protected override string RoutingKey => RoutingKeys.RefundProcessed;
        protected override string ExchangeType => Client.ExchangeType.Direct.ToString().ToLower();

        protected override async Task ProcessEventAsync(
            RefundProcessedEvent @event,
            IServiceProvider serviceProvider)
        {
            var handler = serviceProvider.GetService<IEventHandler<RefundProcessedEvent>>();

            if (handler != null)
            {
                await handler.HandleAsync(@event);
            }
            else
            {
                //_logger.LogWarning(
                //    "No handler found for RefundProcessedEvent. OrderId: {OrderId}",
                //    @event.OrderId);
            }
        }
    }
}
