using MassTransit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TorrentManager.Infra.AMQP.Bus
{
    public static class MassTransitBusConfigurator
    {
        public static void Configure(
            IBusRegistrationConfigurator x)
        {
            x.SetKebabCaseEndpointNameFormatter();
        }
    }
}
