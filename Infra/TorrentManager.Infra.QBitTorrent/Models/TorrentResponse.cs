using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TorrentManager.Infra.QBitTorrent.Models
{
    public class TorrentResponse
    {
        public string Hash { get; set; }
        public string Name { get; set; }
        public long Size { get; set; }
        public long Completed { get; set; }
        public string Magnet_uri { get; set; }
        public string Save_path { get; set; }
    }
}
