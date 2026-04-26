using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TorrentManager.Infra.Quartz.Configuration
{
    public class QuartzOptions
    {
        public List<JobOptions> Jobs { get; set; }
    }

    public class JobOptions
    {
        public string Name { get; set; }

        public string Type { get; set; }

        public string Cron { get; set; }
    }
}
