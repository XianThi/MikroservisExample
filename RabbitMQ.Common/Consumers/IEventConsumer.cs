using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RabbitMQ.Common.Consumers
{
    public interface IEventConsumer
    {
        void StartConsuming(string queueName);
        void StopConsuming();
    }
}
