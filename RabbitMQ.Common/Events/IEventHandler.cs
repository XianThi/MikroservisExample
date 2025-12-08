using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RabbitMQ.Common.Events
{
    public interface IEventHandler<TEvent> where TEvent : BaseEvent
    {
        Task HandleAsync(TEvent @event);
    }
}
