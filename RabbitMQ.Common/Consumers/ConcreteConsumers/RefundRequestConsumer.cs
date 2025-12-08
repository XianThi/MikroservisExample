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
    public class RefundRequestConsumer : EventConsumer<RefundRequestEvent>
    {
        public RefundRequestConsumer(
            IServiceProvider serviceProvider,
            IOptions<RabbitMQSettings> settings,
            ILogger<RefundRequestConsumer> logger)
            : base(serviceProvider, settings, logger)
        {
        }

        protected override string QueueName => "refund.requested.queue";
        protected override string ExchangeName => ExchangeNames.PaymentExchange;
        protected override string RoutingKey => RoutingKeys.RefundRequested;
        protected override string ExchangeType => Client.ExchangeType.Direct.ToString().ToLower();

        protected override async Task ProcessEventAsync(
            RefundRequestEvent @event,
            IServiceProvider serviceProvider)
        {
            var handler = serviceProvider.GetService<IEventHandler<RefundRequestEvent>>();

            if (handler != null)
            {
                await handler.HandleAsync(@event);
            }
            else
            {
                //_logger.LogWarning(
                //    "No handler found for RefundRequestEvent. OrderId: {OrderId}",
                //    @event.OrderId);
            }
        }
    }
}
