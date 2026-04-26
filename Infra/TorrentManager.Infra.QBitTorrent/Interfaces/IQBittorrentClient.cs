using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TorrentManager.Infra.QBitTorrent.Models;

namespace TorrentManager.Infra.QBitTorrent.Interfaces
{
    public interface IQBittorrentClient
    {
        Task<TorrentResponse> AddMagnetAsync(string magnetLink);
        Task DeleteTorrentAsync(string hash);
        Task<List<TorrentResponse>?> GetDownloadingTorrentsAsync();
        Task<List<TorrentResponse>?> GetTorrentsAsync();
    }
}
