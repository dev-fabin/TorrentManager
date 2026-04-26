using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TorrentManager.Infra.EntityFramework.Providers
{
    using Microsoft.EntityFrameworkCore;

    public class PostgreSqlProvider : IDatabaseProvider
    {
        public void Configure(DbContextOptionsBuilder builder, string connectionString)
        {
            builder.UseNpgsql(connectionString, x =>
            {
                x.MigrationsAssembly(typeof(PostgreSqlProvider).Assembly.FullName);
            });
        }
    }
}
