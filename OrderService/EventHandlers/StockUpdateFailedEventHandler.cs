using OrderService.Entities;
using OrderService.Interfaces;
using RabbitMQ.Common.Events;
using RabbitMQ.Common.Publishers;

namespace OrderService.EventHandlers
{
    public class StockUpdateFailedEventHandler : IEventHandler<StockUpdateFailedEvent>
    {
        private readonly ILogger<StockUpdateFailedEventHandler> _logger;
        private readonly IOrderService _orderService;
        private readonly IEventPublisher _eventPublisher;

        public StockUpdateFailedEventHandler(
            ILogger<StockUpdateFailedEventHandler> logger,
            IOrderService orderService,
            IEventPublisher eventPublisher)
        {
            _logger = logger;
            _orderService = orderService;
            _eventPublisher = eventPublisher;
        }

        public async Task HandleAsync(StockUpdateFailedEvent @event)
        {
            _logger.LogWarning(
                "Stock update failed for OrderId: {OrderId}. Failed items: {FailedCount}, Reason: {Reason}",
                @event.OrderId, @event.FailedItems.Count, @event.Reason);

            // 1. Sipariş durumunu güncelle
            await _orderService.UpdateOrderStatusAsync(@event.OrderId, OrderStatus.StockUpdateFailed);

            // 2. Siparişi veritabanından al (amount için)
            var order = await _orderService.GetOrderByIdAsync(@event.OrderId);

            if (order != null)
            {
                // 3. Ödeme iade talebi gönder
                var refundEvent = new RefundRequestEvent
                {
                    OrderId = @event.OrderId,
                    Amount = order.TotalPrice,
                    Reason = @event.Reason ?? $"Stock update failed for {string.Join(", ", @event.FailedItems.Select(f => $"Product {f.ProductId}"))}",
                    RefundType = RefundType.Full
                };

                await _eventPublisher.PublishAsync(
                    refundEvent,
                    "payment.exchange",
                    "refund.requested");

                _logger.LogInformation(
                    "Refund requested for OrderId: {OrderId}, Amount: {Amount}",
                    @event.OrderId, refundEvent.Amount);
            }
            else
            {
                _logger.LogError("Order not found for OrderId: {OrderId}", @event.OrderId);
            }
        }
    }
}
