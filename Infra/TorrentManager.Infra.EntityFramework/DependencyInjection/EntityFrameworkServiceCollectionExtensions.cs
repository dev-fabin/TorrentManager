using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TorrentManager.Infra.EntityFramework.Options;
using TorrentManager.Infra.EntityFramework.Providers;
using TorrentManager.Infra.EntityFramework.UnitOfWork;

namespace TorrentManager.Infra.EntityFramework.DependencyInjection
{
    public static class EntityFrameworkServiceCollectionExtensions
    {
        public static IServiceCollection AddEntityFrameworkInfrastructure<TContext>(
            this IServiceCollection services,
            IConfiguration configuration)
            where TContext : DbContext
        {
            var options = new DatabaseOptions();

            configuration.GetSection("Database").Bind(options);

            var provider = DatabaseProviderResolver.Resolve(options.Provider);

            services.AddDbContext<TContext>(builder =>
            {
                provider.Configure(builder, options.ConnectionString);
            });

            services.AddScoped<DbContext>(sp => sp.GetRequiredService<TContext>());

            services.AddScoped<IUnitOfWork, EfUnitOfWork>();

            return services;
        }
    }
    public static class DatabaseProviderResolver
    {
        public static IDatabaseProvider Resolve(string provider)
        {
            return provider.ToLower() switch
            {
                "postgresql" => new PostgreSqlProvider(),
                "sqlserver" => new SqlServerProvider(),
                "mysql" => new MySqlProvider(),
                _ => throw new Exception($"Provider {provider} not supported")
            };
        }
    }
}
