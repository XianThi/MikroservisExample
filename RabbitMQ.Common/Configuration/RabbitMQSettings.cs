using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RabbitMQ.Common.Configuration
{
    public class RabbitMQSettings
    {
        public string Host { get; set; } = "rabbitmq";
        public int Port { get; set; } = 5672;
        public string Username { get; set; } = "admin";
        public string Password { get; set; } = "admin";
        public string VirtualHost { get; set; } = "/";

        // Retry ayarları
        public int RetryCount { get; set; } = 3;
        public int RetryIntervalMs { get; set; } = 2000;

        // Queue ayarları
        public bool DurableQueues { get; set; } = true;
        public bool PersistentMessages { get; set; } = true;
    }
}
