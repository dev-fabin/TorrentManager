using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TorrentManager.Data.EF.Context;
using TorrentManager.Domain.Entities;
using TorrentManager.Domain.Enums;
using TorrentManager.Domain.Repositories;
using TorrentManager.Infra.EntityFramework.Repositories;

namespace TorrentManager.Data.EF.Repositories
{
    public class TorrentDownloadRepository : Repository<TorrentDownload>, ITorrentDownloadRepository
    {
        protected readonly AppDbContext _dbSet;
        public TorrentDownloadRepository(AppDbContext context) : base(context)
        {
            _dbSet = context;
        }

        public TorrentDownload GetByMagnet(string magnet)
        {
            return _dbSet.TorrentDownload.FirstOrDefault(x => x.MagnetLink == magnet);
        }

        public List<TorrentDownload> GetProgressTorrents()
        {
            return _dbSet.TorrentDownload.Where(x => x.Status == DownloadStatus.Started || x.Status == DownloadStatus.InProgress).ToList();
        }
    }
}
