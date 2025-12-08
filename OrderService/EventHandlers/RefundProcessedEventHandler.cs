using OrderService.Entities;
using OrderService.Interfaces;
using RabbitMQ.Common.Events;

namespace OrderService.EventHandlers
{
    public class RefundProcessedEventHandler : IEventHandler<RefundProcessedEvent>
    {
        private readonly ILogger<RefundProcessedEventHandler> _logger;
        private readonly IOrderService _orderService;

        public RefundProcessedEventHandler(
            ILogger<RefundProcessedEventHandler> logger,
            IOrderService orderService)
        {
            _logger = logger;
            _orderService = orderService;
        }

        public async Task HandleAsync(RefundProcessedEvent @event)
        {
            _logger.LogInformation(
                "Processing refund result for OrderId: {OrderId}, Status: {Status}",
                @event.OrderId, @event.Status);

            if (@event.Status == RefundStatus.Completed)
            {
                // İade başarılı, sipariş durumunu güncelle
                await _orderService.UpdateOrderStatusAsync(@event.OrderId, OrderStatus.Refunded);

                _logger.LogInformation(
                    "Order {OrderId} marked as Refunded",
                    @event.OrderId);

                // İade edilen sipariş için stokları geri ekle event'i gönder
                // (Bu kısım iş mantığınıza bağlı)
            }
            else
            {
                // İade başarısız
                await _orderService.UpdateOrderStatusAsync(@event.OrderId, OrderStatus.RefundFailed);

                _logger.LogWarning(
                    "Refund failed for OrderId: {OrderId}. Reason: {Reason}",
                    @event.OrderId, @event.FailureReason);
            }
        }
    }
}
