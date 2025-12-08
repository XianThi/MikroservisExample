using PaymentService.Data;
using PaymentService.Entities;
using PaymentService.Interfaces;

namespace PaymentService.Infrastructure
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly PaymentDbContext _paymentDbContext;
        public PaymentRepository(PaymentDbContext paymentDbContext)
        {
            _paymentDbContext = paymentDbContext;
        }

        public async Task<Payment> ProcessPaymentAsync(int orderId, decimal amount, int customerId)
        {
            var payment = await _paymentDbContext.Payments.AddAsync(new Payment
            {
                OrderId = orderId,
                TotalAmount = amount,
                CustomerId = customerId,
                PaymentDate = DateTime.UtcNow,
                IsSuccessful = true,
                FailureReason = string.Empty
            });
            await _paymentDbContext.SaveChangesAsync();
            return payment.Entity;
        }
    }
}
