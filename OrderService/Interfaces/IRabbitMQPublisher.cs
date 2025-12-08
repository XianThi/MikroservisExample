using RabbitMQ.Common.Events;

namespace OrderService.Interfaces
{
    public interface IRabbitMQPublisher
    {
        Task PublishOrderCreatedAsync(OrderCreatedEvent orderEvent);
        Task PublishOrderPaidAsync(OrderPaidEvent orderPaidEvent);
    }
}
