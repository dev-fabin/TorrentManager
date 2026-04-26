using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TorrentManager.Contracts.Messages
{
    public class RequestDownloadMessage
    {
        public RequestDownloadMessage(string magnet)
        {
            Magnet = magnet;
        }
        public string Magnet { get; }
    }
}
