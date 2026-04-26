using MassTransit;
using MassTransit.DependencyInjection.Registration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using TorrentManager.Infra.AMQP.Bus;
using TorrentManager.Infra.AMQP.Configuration;
using TorrentManager.Infra.AMQP.Consumers;
using TorrentManager.Infra.AMQP.Publishers;

namespace TorrentManager.Infra.AMQP.DependencyInjection
{
    public static class AmqpServiceCollectionExtensions
    {
        public static IServiceCollection AddAmqpMessaging(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var rabbitOptions = new RabbitMqOptions();
            configuration.GetSection("RabbitMq").Bind(rabbitOptions);

            var messagingOptions = new MessagingOptions();
            configuration.GetSection("Messaging").Bind(messagingOptions);

            services.AddMassTransit(x =>
            {
                foreach (var queue in messagingOptions.Queues)
                {
                    var consumerType =
                        ConsumerTypeResolver.Resolve(queue.Consumer);

                    x.AddConsumer(consumerType);
                }

                x.UsingRabbitMq((context, cfg) =>
                {
                    cfg.Host(
                        rabbitOptions.Host,
                        rabbitOptions.VirtualHost,
                        h =>
                        {
                            h.Username(rabbitOptions.Username);
                            h.Password(rabbitOptions.Password);
                        });

                    MassTransitQueueConfigurator.ConfigureQueues(
                        cfg,
                        context,
                        messagingOptions);
                });
            });

            services.AddScoped<IMessagePublisher, MessagePublisher>();

            return services;
        }

        public static IServiceCollection AddAmqpPublisher(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddMassTransit(x =>
            {
                x.UsingRabbitMq((context, cfg) =>
                {
                    var rabbitOptions = new RabbitMqOptions();
                    configuration.GetSection("RabbitMq").Bind(rabbitOptions);
                    cfg.Host(
                        rabbitOptions.Host,
                        rabbitOptions.VirtualHost,
                        h =>
                        {
                            h.Username(rabbitOptions.Username);
                            h.Password(rabbitOptions.Password);
                        });
                });
            });

            services.AddScoped<IMessagePublisher, MessagePublisher>();

            return services;
        }
    }
}
