using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TorrentManager.Infra.QBitTorrent.Configuration
{
    public class QBitTorrentClientOptions
    {
        public string BaseAddress { get; set; } = string.Empty;
        public string Username { get; set; }
        public string Password { get; set; }
    }
}
