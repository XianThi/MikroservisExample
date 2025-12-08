using RabbitMQ.Common.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RabbitMQ.Common.Publishers
{
    public interface IEventPublisher
    {
        Task PublishAsync<TEvent>(TEvent @event, string exchange, string routingKey)
            where TEvent : BaseEvent;

        Task PublishAsync<TEvent>(TEvent @event, string exchange, string routingKey,
            IDictionary<string, object> headers)
            where TEvent : BaseEvent;
    }
}
