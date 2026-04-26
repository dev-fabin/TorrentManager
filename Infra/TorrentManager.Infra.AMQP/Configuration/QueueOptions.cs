using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TorrentManager.Infra.AMQP.Configuration
{
    public class QueueOptions
    {
        public string Name { get; set; }

        public string Consumer { get; set; }

        public ushort PrefetchCount { get; set; }

        public int ConcurrentConsumers { get; set; }

        public int RetryCount { get; set; }

        public int RetryIntervalSeconds { get; set; }

        public string DeadLetterQueue { get; set; }
    }
}
