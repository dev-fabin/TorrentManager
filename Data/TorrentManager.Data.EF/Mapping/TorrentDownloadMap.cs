using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TorrentManager.Domain.Entities;

namespace TorrentManager.Data.EF.Mapping
{
    public class TorrentDownloadMap : IEntityTypeConfiguration<TorrentDownload>
    {
        public void Configure(EntityTypeBuilder<TorrentDownload> builder)
        {
            builder.ToTable("TorrentDownload");
            builder.HasKey(t => t.Id);
            builder.Property(t => t.MagnetLink)
                .IsRequired()
                .HasMaxLength(500);
            builder.Property(t => t.SourcePath)
                .HasMaxLength(500);
            builder.Property(t => t.DestinyPath)
                .HasMaxLength(500);
            builder.Property(t => t.FileName)
                .HasMaxLength(255);
            builder.Property(t => t.PathName)
                .HasMaxLength(255);
            builder.Property(t => t.Status)
                .IsRequired();
            builder.Property(t => t.ErrorMessage)
                .HasMaxLength(1000);
        }
    }
}
