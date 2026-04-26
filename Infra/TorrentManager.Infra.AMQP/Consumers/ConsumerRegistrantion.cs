using MassTransit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace TorrentManager.Infra.AMQP.Consumers
{
    public static class ConsumerRegistration
    {
        public static void RegisterConsumers(
            IBusRegistrationConfigurator cfg,
            Assembly assembly)
        {
            cfg.AddConsumers(assembly);
        }
    }
}
