using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TorrentManager.Application.Interfaces
{
    public interface ITorrentService
    {
        Task CheckProgressTorrents();
        Task RequestDownload(string magnet, string pathName);
        Task StartDownload(string magnet);
    }
}
