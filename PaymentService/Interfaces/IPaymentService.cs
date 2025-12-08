using PaymentService.Entities;
using RabbitMQ.Common.Events;

namespace PaymentService.Interfaces
{
    public interface IPaymentService
    {
        Task<PaymentResult> ProcessPaymentAsync(int orderId, decimal totalAmount, int customerId);
        Task<RefundResult> ProcessRefundAsync(int orderId, decimal amount, string reason);
    }
}
