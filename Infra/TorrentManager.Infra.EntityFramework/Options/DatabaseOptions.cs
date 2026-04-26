using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TorrentManager.Infra.EntityFramework.Options
{
    public class DatabaseOptions
    {
        public string Provider { get; set; }

        public string ConnectionString { get; set; }
    }
}
