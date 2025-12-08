using PaymentService.Entities;

namespace PaymentService.Interfaces
{
    public interface IPaymentRepository
    {
        Task<Payment> ProcessPaymentAsync(int orderId, decimal amount, int customerId);
    }
}
