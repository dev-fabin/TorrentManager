using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TorrentManager.Domain.Entities;
using TorrentManager.Infra.EntityFramework.Repositories;

namespace TorrentManager.Domain.Repositories
{
    public interface ITorrentDownloadRepository : IRepository<TorrentDownload>
    {
        TorrentDownload GetByMagnet(string magnet);
        List<TorrentDownload> GetProgressTorrents();
    }
}
