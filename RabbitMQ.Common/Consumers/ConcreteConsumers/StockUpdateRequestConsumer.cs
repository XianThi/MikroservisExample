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
    public class StockUpdateRequestConsumer : EventConsumer<StockUpdateRequestEvent>
    {
        public StockUpdateRequestConsumer(
           IServiceProvider serviceProvider,
           IOptions<RabbitMQSettings> settings,
           ILogger<StockUpdateRequestConsumer> logger)
           : base(serviceProvider, settings, logger)
        {
        }

        protected override string QueueName => "stock.update.request.queue";
        protected override string ExchangeName => ExchangeNames.ProductExchange;
        protected override string RoutingKey => RoutingKeys.StockReduced;
        protected override string ExchangeType => RabbitMQ.Client.ExchangeType.Direct.ToString().ToLower();

        protected override async Task ProcessEventAsync(
            StockUpdateRequestEvent @event,
            IServiceProvider serviceProvider)
        {
            var handler = serviceProvider.GetService<IEventHandler<StockUpdateRequestEvent>>();
            await handler.HandleAsync(@event);
        }
    }
}
