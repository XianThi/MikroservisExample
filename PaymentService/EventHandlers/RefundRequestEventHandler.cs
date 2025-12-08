using PaymentService.Interfaces;
using RabbitMQ.Common.Events;
using RabbitMQ.Common.Publishers;

namespace PaymentService.EventHandlers
{
    public class RefundRequestEventHandler : IEventHandler<RefundRequestEvent>
    {
        private readonly ILogger<RefundRequestEventHandler> _logger;
        private readonly IPaymentService _paymentService;
        private readonly IEventPublisher _eventPublisher;

        public RefundRequestEventHandler(
            ILogger<RefundRequestEventHandler> logger,
            IPaymentService paymentService,
            IEventPublisher eventPublisher)
        {
            _logger = logger;
            _paymentService = paymentService;
            _eventPublisher = eventPublisher;
        }

        public async Task HandleAsync(RefundRequestEvent @event)
        {
            _logger.LogInformation(
                "Processing refund request for OrderId: {OrderId}, Amount: {Amount}, Reason: {Reason}",
                @event.OrderId, @event.Amount, @event.Reason);

            try
            {
                // Ödeme iade işlemini gerçekleştir
                var refundResult = await _paymentService.ProcessRefundAsync(
                    @event.OrderId,
                    @event.Amount,
                    @event.Reason);

                // İade işlemi sonucunu yayınla
                var refundProcessedEvent = new RefundProcessedEvent
                {
                    OrderId = @event.OrderId,
                    PaymentId = refundResult.PaymentId,
                    RefundId = refundResult.RefundId,
                    Amount = @event.Amount,
                    Status = refundResult.IsSuccessful ?
                        RefundStatus.Completed : RefundStatus.Failed,
                    FailureReason = refundResult.FailureReason,
                    ProcessedAt = DateTime.UtcNow
                };

                await _eventPublisher.PublishAsync(
                    refundProcessedEvent,
                    "payment.exchange",
                    "refund.processed");

                _logger.LogInformation(
                    "Refund processed for OrderId: {OrderId}, Status: {Status}",
                    @event.OrderId, refundProcessedEvent.Status);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error processing refund for OrderId: {OrderId}",
                    @event.OrderId);

                // İade başarısız event'i
                var failedRefundEvent = new RefundProcessedEvent
                {
                    OrderId = @event.OrderId,
                    Amount = @event.Amount,
                    Status = RefundStatus.Failed,
                    FailureReason = ex.Message,
                    ProcessedAt = DateTime.UtcNow
                };

                await _eventPublisher.PublishAsync(
                    failedRefundEvent,
                    "payment.exchange",
                    "refund.processed");
            }
        }
    }
}
