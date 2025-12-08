using OrderService.Interfaces;
using RabbitMQ.Common.Events;
using RabbitMQ.Common.Publishers;

namespace OrderService.Infrastructure
{
    public class RabbitMQPublisher : IRabbitMQPublisher
    {
        private readonly IEventPublisher _eventPublisher;

        public RabbitMQPublisher(IEventPublisher eventPublisher)
        {
            _eventPublisher = eventPublisher;
        }

        public async Task PublishOrderCreatedAsync(OrderCreatedEvent orderEvent)
        {
            await _eventPublisher.PublishAsync(
                orderEvent,
                "order.exchange",
                "order.created");
        }

        public async Task PublishOrderPaidAsync(OrderPaidEvent orderPaidEvent)
        {
            await _eventPublisher.PublishAsync(
                orderPaidEvent,
                "order.exchange",
                "order.paid");
        }
    }
}
