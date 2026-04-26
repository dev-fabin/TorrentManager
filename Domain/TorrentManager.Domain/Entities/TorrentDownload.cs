using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TorrentManager.Domain.Enums;

namespace TorrentManager.Domain.Entities
{
    public class TorrentDownload 
    {
        public TorrentDownload(Guid id, string magnetLink, string pathName)
        {
            Id = id;
            MagnetLink = magnetLink;
            PathName = pathName;
            Status = DownloadStatus.InQueue;
        }
        public Guid Id { get; private set; }
        public string MagnetLink { get; private set; }
        public string? SourcePath { get; set; }
        public string? DestinyPath { get; set; }
        public string? FileName { get; set; }
        public DownloadStatus Status { get; set; }
        public string? ErrorMessage { get; set; }
        public string PathName { get; set; }

        public void MarkAsCompleted()
        {
            Status = DownloadStatus.Completed;
        }
        public void MarkAsFailed()
        {
            Status = DownloadStatus.Failed;
        }
        public void MarkAsFailed(string message) {
            Status = DownloadStatus.Failed;
            ErrorMessage = message;
        }
    }
}
