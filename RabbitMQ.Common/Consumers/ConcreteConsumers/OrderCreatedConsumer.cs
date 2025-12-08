using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Common.Configuration;
using RabbitMQ.Common.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RabbitMQ.Common.Consumers.ConcreteConsumers
{

    public class OrderCreatedConsumer : EventConsumer<OrderCreatedEvent>
    {
        public OrderCreatedConsumer(
            IServiceProvider serviceProvider,
            IOptions<RabbitMQSettings> settings,
            ILogger<OrderCreatedConsumer> logger)
            : base(serviceProvider, settings, logger)
        {
        }

        protected override string QueueName => QueueNames.OrderCreated;
        protected override string ExchangeName => ExchangeNames.OrderExchange;
        protected override string RoutingKey => RoutingKeys.OrderCreated;
        protected override string ExchangeType => RabbitMQ.Client.ExchangeType.Direct.ToString().ToLower();

        protected override async Task ProcessEventAsync(
            OrderCreatedEvent @event,
            IServiceProvider serviceProvider)
        {
            // Generic handler kullan
            var handler = serviceProvider.GetService<IEventHandler<OrderCreatedEvent>>();

            if (handler != null)
            {
                await handler.HandleAsync(@event);
            }
            else
            {
                throw new Exception("Test");
            }
        }
    }
}
