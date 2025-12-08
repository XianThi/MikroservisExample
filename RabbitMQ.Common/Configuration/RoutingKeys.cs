using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RabbitMQ.Common.Configuration
{
    public static class RoutingKeys
    {
        public const string OrderCreated = "order.created";
        public const string OrderPaid = "order.paid";
        public const string OrderCancelled = "order.cancelled";
        public const string PaymentCompleted = "payment.completed";
        public const string PaymentFailed = "payment.failed";
        public const string StockReduced = "stock.reduced";
        public const string StockIncreased = "stock.increased";
        public const string StockUpdated = "stock.updated"; 
        public const string InsufficientStock = "stock.insufficient";
        public const string StockUpdateFailed = "stock.update.failed";
        public const string RefundRequested = "refund.requested";
        public const string RefundProcessed = "refund.processed";
        public const string OrderRefunded = "order.refunded";
    }
}
