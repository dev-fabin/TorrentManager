using MassTransit.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TorrentManager.Application.Interfaces;
using TorrentManager.Application.Services;
using TorrentManager.Contracts.Messages;

namespace TorrentManager.Application.DependencyInjection 
{
    public static class ApplicationServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<ITorrentService, TorrentService>();
            return services;

        }
    }
}
