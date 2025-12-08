using PaymentService.Interfaces;
using RabbitMQ.Common.Configuration;
using RabbitMQ.Common.Events;
using RabbitMQ.Common.Publishers;

namespace PaymentService.EventHandlers
{
    public class OrderCreatedEventHandler : IEventHandler<OrderCreatedEvent>
    {
        private readonly ILogger<OrderCreatedEventHandler> _logger;
        private readonly IPaymentService _paymentService;
        private readonly IEventPublisher _eventPublisher;

        public OrderCreatedEventHandler(
            ILogger<OrderCreatedEventHandler> logger,
            IPaymentService paymentService,
            IEventPublisher eventPublisher)
        {
            _logger = logger;
            _paymentService = paymentService;
            _eventPublisher = eventPublisher;
        }

        public async Task HandleAsync(OrderCreatedEvent @event)
        {
            _logger.LogInformation(
                "Processing payment for OrderId: {OrderId}, Amount: {TotalAmount}",
                @event.OrderId, @event.TotalAmount);

            try
            {
                // Ödeme işlemini gerçekleştir
                var paymentResult = await _paymentService.ProcessPaymentAsync(
                    @event.OrderId,
                    @event.TotalAmount,
                    @event.CustomerId);

                // Ödeme sonucunu event olarak yayınla
                var paymentEvent = new PaymentProcessedEvent
                {
                    PaymentId = paymentResult.Id,
                    OrderId = @event.OrderId,
                    Amount = @event.TotalAmount,
                    Status = paymentResult.IsSuccessful ?
                        PaymentStatus.Completed : PaymentStatus.Failed,
                    FailureReason = paymentResult.FailureReason
                };

                await _eventPublisher.PublishAsync(
                    paymentEvent,
                    ExchangeNames.PaymentExchange,
                    paymentResult.IsSuccessful ? RoutingKeys.PaymentCompleted :RoutingKeys.PaymentFailed);

                _logger.LogInformation(
                    "Payment processed for OrderId: {OrderId}, Status: {Status}",
                    @event.OrderId, paymentEvent.Status);
            }
            catch (Exception ex)
            {
                // Ödeme başarısız event'i yayınla
                var failedEvent = new PaymentProcessedEvent
                {
                    OrderId = @event.OrderId,
                    Amount = @event.TotalAmount,
                    Status = PaymentStatus.Failed,
                    FailureReason = ex.Message
                };
                await _eventPublisher.PublishAsync(
                    failedEvent,
                    ExchangeNames.PaymentExchange,
                    RoutingKeys.PaymentFailed);
            }
        }
    }
}
