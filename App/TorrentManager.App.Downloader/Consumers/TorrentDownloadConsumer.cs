using MassTransit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TorrentManager.Application.Interfaces;
using TorrentManager.Contracts.Messages;

namespace TorrentManager.App.Downloader.Consumers
{
    public class TorrentDownloadConsumer :
        IConsumer<RequestDownloadMessage>
    {
        private readonly ITorrentService _torrentService;
        public TorrentDownloadConsumer(ITorrentService torrentService) 
        {
            _torrentService = torrentService;
        }

        public async Task Consume(
            ConsumeContext<RequestDownloadMessage> context)
        {
            var magnet = context.Message.Magnet;

            Console.WriteLine($"Downloading {magnet}");

            await _torrentService.StartDownload(magnet);

            await Task.CompletedTask;
        }
    }
}
