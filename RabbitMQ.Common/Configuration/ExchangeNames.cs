using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RabbitMQ.Common.Configuration
{
    public static class ExchangeNames
    {
        public const string OrderExchange = "order.exchange";
        public const string PaymentExchange = "payment.exchange";
        public const string ProductExchange = "product.exchange";
        public const string DeadLetterExchange = "dead.letter.exchange";
    }
}
