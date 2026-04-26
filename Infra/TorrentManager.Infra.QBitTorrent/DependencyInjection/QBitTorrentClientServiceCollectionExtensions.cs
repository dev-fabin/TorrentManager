using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TorrentManager.Infra.QBitTorrent.Clients;
using TorrentManager.Infra.QBitTorrent.Configuration;
using TorrentManager.Infra.QBitTorrent.Interfaces;

namespace TorrentManager.Infra.QBitTorrent.DependencyInjection
{
    public static class QBitTorrentClientServiceCollectionExtensions
    {
        public static IServiceCollection AddQBitTorrentClient(
            this IServiceCollection services,
            Action<QBitTorrentClientOptions> configure)
        {
            var options = new QBitTorrentClientOptions();

            configure(options);

            services.AddHttpClient<IQBittorrentClient, QBitTorrentClient>(client =>
            {
                client.BaseAddress = new Uri(options.BaseAddress);
            });

            return services;
        }
    }
}
