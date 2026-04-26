using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TorrentManager.Application.Commands
{
    public class TorrentCommand
    {
        public string Magnet { get; set; }
        public string PathName { get; set; }
    }
}
