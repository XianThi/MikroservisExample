using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RabbitMQ.Common.Events
{
    public abstract class BaseEvent
    {
        public Guid EventId { get; private set; }
        public DateTime CreationDate { get; private set; }

        protected BaseEvent()
        {
            EventId = Guid.NewGuid();
            CreationDate = DateTime.UtcNow;
        }
    }
}
