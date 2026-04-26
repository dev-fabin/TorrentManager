using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TorrentManager.Infra.AMQP.Configuration
{
    public class MessagingOptions
    {
        public List<QueueOptions> Queues { get; set; }
    }
}
