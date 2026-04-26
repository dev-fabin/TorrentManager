using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TorrentManager.Data.EF.Mapping;
using TorrentManager.Domain.Entities;
using TorrentManager.Infra.EntityFramework.Context;

namespace TorrentManager.Data.EF.Context
{
    public class AppDbContext : Infra.EntityFramework.Context.AppDbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<TorrentDownload> TorrentDownload { get; internal set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<TorrentDownload>(new TorrentDownloadMap().Configure);
            // Configure your entity mappings here
        }
    }
}
