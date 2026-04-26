using MassTransit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TorrentManager.Infra.AMQP.Configuration;

namespace TorrentManager.Infra.AMQP.Consumers
{
    public static class MassTransitQueueConfigurator
    {
        public static void ConfigureQueues(
            IRabbitMqBusFactoryConfigurator cfg,
            IBusRegistrationContext context,
            MessagingOptions options)
        {
            foreach (var queue in options.Queues)
            {
                var consumerType = ConsumerTypeResolver.Resolve(queue.Consumer);

                cfg.ReceiveEndpoint(queue.Name, endpoint =>
                {
                    endpoint.PrefetchCount = queue.PrefetchCount;

                    endpoint.ConcurrentMessageLimit = queue.ConcurrentConsumers;

                    endpoint.UseMessageRetry(r =>
                    {
                        r.Interval(
                            queue.RetryCount,
                            TimeSpan.FromSeconds(queue.RetryIntervalSeconds));
                    });

                    endpoint.ConfigureConsumer(context, consumerType);
                });
            }
        }
    }
}
