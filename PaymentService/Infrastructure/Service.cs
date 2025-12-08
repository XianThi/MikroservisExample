using Microsoft.Extensions.Logging;
using PaymentService.Entities;
using PaymentService.Interfaces;
using RabbitMQ.Common.Events;
using RabbitMQ.Common.Publishers;

namespace PaymentService.Infrastructure
{
    public class Service : IPaymentService
    {
        private readonly IPaymentRepository _paymentRepository;

        public Service(IPaymentRepository paymentRepository)
        {
            _paymentRepository = paymentRepository;
        }
        public async Task<PaymentResult> ProcessPaymentAsync(int orderId, decimal totalAmount, int customerId)
        {
            var payment = await _paymentRepository.ProcessPaymentAsync(orderId, totalAmount, customerId);
            return new PaymentResult
            {
                Id = payment.Id,
                IsSuccessful = payment.IsSuccessful,
                FailureReason = payment.FailureReason
            };
        }

        public Task<RefundResult> ProcessRefundAsync(int orderId, decimal amount, string reason)
        {
            throw new NotImplementedException();
        }
    }
}
