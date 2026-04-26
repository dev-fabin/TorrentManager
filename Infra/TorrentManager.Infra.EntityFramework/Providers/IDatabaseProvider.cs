using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TorrentManager.Infra.EntityFramework.Providers
{
    public interface IDatabaseProvider
    {
        void Configure(DbContextOptionsBuilder builder, string connectionString);
    }
}
