using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RabbitMQ.Common.Configuration
{
    public static class QueueNames
    {
        public const string OrderCreated = "order.created.queue";
        public const string PaymentProcessed = "payment.processed.queue";
        public const string StockUpdated = "stock.updated.queue";

        // Dead letter queues
        public const string DeadLetter = "dead.letter.queue";
    }
}
