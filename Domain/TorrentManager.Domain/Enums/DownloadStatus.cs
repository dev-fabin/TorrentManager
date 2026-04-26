using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TorrentManager.Domain.Enums
{
    public enum DownloadStatus
    {
        InQueue,
        Started,
        InProgress,
        Completed,
        Failed
    }
}
