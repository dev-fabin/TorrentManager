using System;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;

namespace TorrentManager.Infra.EntityFramework.Providers
{
    public class MySqlProvider : IDatabaseProvider
    {
        public void Configure(DbContextOptionsBuilder builder, string connectionString)
        {
            // Detecta automaticamente a versão do servidor e configura o EF Core para MySQL (Pomelo)
            builder.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
        }
    }
}
