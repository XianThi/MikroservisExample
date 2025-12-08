using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RabbitMQ.Common.Events
{
    public class PaymentProcessedEvent : BaseEvent
    {
        public int PaymentId { get; set; }
        public int OrderId { get; set; }
        public decimal Amount { get; set; }
        public PaymentStatus Status { get; set; }
        public string? FailureReason { get; set; }
    }

    public enum PaymentStatus
    {
        Pending,
        Completed,
        Failed,
        Refunded
    }

    public class RefundRequestEvent : BaseEvent
    {
        public int OrderId { get; set; }
        public int PaymentId { get; set; } // Ödeme ID'si (opsiyonel)
        public decimal Amount { get; set; }
        public string Reason { get; set; } = string.Empty;
        public RefundType RefundType { get; set; } = RefundType.Full;
    }

    public class RefundProcessedEvent : BaseEvent
    {
        public int OrderId { get; set; }
        public int PaymentId { get; set; }
        public int RefundId { get; set; }
        public decimal Amount { get; set; }
        public RefundStatus Status { get; set; }
        public string? FailureReason { get; set; }
        public DateTime ProcessedAt { get; set; }
    }

    // İade tipi enum'u
    public enum RefundType
    {
        Full,     // Tam iade
        Partial,  // Kısmi iade
        Credit    // Kredi olarak iade
    }

    // İade durumu enum'u
    public enum RefundStatus
    {
        Pending,
        Completed,
        Failed,
        Cancelled
    }

}
