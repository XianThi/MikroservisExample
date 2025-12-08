using OrderService.Entities;
using OrderService.Interfaces;
using RabbitMQ.Common.Configuration;
using RabbitMQ.Common.Events;
using RabbitMQ.Common.Publishers;

namespace OrderService.EventHandlers
{
    public class PaymentProcessedEventHandler : IEventHandler<PaymentProcessedEvent>
    {
        private readonly ILogger<PaymentProcessedEventHandler> _logger;
        private readonly IOrderService _orderService;
        private readonly IEventPublisher _eventPublisher;

        public PaymentProcessedEventHandler(
            ILogger<PaymentProcessedEventHandler> logger,
            IOrderService orderService,
            IEventPublisher eventPublisher)
        {
            _logger = logger;
            _orderService = orderService;
            _eventPublisher = eventPublisher;
        }

        public async Task HandleAsync(PaymentProcessedEvent @event)
        {
            if (@event.Status == PaymentStatus.Completed)
            {
                await _orderService.UpdateOrderStatusAsync(@event.OrderId, OrderStatus.Paid);
                var order = await _orderService.GetOrderByIdAsync(@event.OrderId);
                var stockUpdateEvent = new StockUpdateRequestEvent
                {
                    OrderId = @event.OrderId,
                    Items = order.Items.Select(i => new OrderItemDto
                    {
                        ProductId = i.ProductId,
                        Quantity = i.Quantity,
                        Price = i.Price
                    }).ToList(),
                    UpdateType = StockUpdateType.Reduce // Stok azalt
                };

                await _eventPublisher.PublishAsync(
                    stockUpdateEvent,
                    ExchangeNames.ProductExchange,
                    RoutingKeys.StockReduced);
            }
            else
            {
                // Ödeme başarısız oldu, siparişi iptal et
                await _orderService.UpdateOrderStatusAsync(@event.OrderId, OrderStatus.PaymentFailed);

                // İptal event'i yayınla (opsiyonel)
                var cancelEvent = new OrderCancelledEvent
                {
                    OrderId = @event.OrderId,
                    Reason = "Payment failed: " + @event.FailureReason
                };

                await _eventPublisher.PublishAsync(
                    cancelEvent,
                    ExchangeNames.OrderExchange,
                    RoutingKeys.OrderCancelled);
            }
        }
    }
}
