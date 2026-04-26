using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TorrentManager.Application.Interfaces;
using TorrentManager.Infra.Quartz.Jobs;

namespace TorrentManager.App.Downloader.Jobs
{
    [DisallowConcurrentExecution]
    public class CheckTorrentsJob : BaseJob
    {
        private readonly ITorrentService _service;
        private readonly ILogger<CheckTorrentsJob> _logger;

        public CheckTorrentsJob(
            ITorrentService service,
            ILogger<CheckTorrentsJob> logger)
        {
            _service = service;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(IJobExecutionContext context)
        {
            _logger.LogInformation("Checking torrents progress...");
            await _service.CheckProgressTorrents();
            _logger.LogInformation("Finished checking torrents progress.");
        }
    }
}
