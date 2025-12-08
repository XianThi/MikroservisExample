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
    public class StockUpdateFailedConsumer : EventConsumer<StockUpdateFailedEvent>
    {
        public StockUpdateFailedConsumer(
            IServiceProvider serviceProvider,
            IOptions<RabbitMQSettings> settings,
            ILogger<StockUpdateFailedConsumer> logger)
            : base(serviceProvider, settings, logger)
        {
        }

        protected override string QueueName => "stock.update.failed.queue";
        protected override string ExchangeName => ExchangeNames.ProductExchange;
        protected override string RoutingKey => RoutingKeys.StockUpdateFailed;
        protected override string ExchangeType => Client.ExchangeType.Direct.ToString().ToLower();

        protected override async Task ProcessEventAsync(
            StockUpdateFailedEvent @event,
            IServiceProvider serviceProvider)
        {
            var handler = serviceProvider.GetService<IEventHandler<StockUpdateFailedEvent>>();

            if (handler != null)
            {
                await handler.HandleAsync(@event);
            }
            else
            {
                //_logger.LogWarning(
                //    "No handler found for StockUpdateFailedEvent. OrderId: {OrderId}",
                //    @event.OrderId);
            }
        }
    }
}
