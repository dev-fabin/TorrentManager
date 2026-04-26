using Microsoft.Extensions.DependencyInjection;
using TorrentManager.Data.EF.Repositories;
using TorrentManager.Domain.Repositories;

namespace TorrentManager.Data.EF.DependencyInjection
{
    public static class RepositoryServiceCollectionExtensions
    {
        public static IServiceCollection AddRepositoryServices(this IServiceCollection services)
        {
            services.AddScoped<ITorrentDownloadRepository, TorrentDownloadRepository>();
            return services;

        }
    }
}
