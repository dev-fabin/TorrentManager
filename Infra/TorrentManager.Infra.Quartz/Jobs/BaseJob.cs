using Microsoft.Extensions.Logging;
using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TorrentManager.Infra.Quartz.Jobs
{
    public abstract class BaseJob : IJob
    {
        public async Task Execute(IJobExecutionContext context)
        {
            await ExecuteAsync(context);
        }

        protected abstract Task ExecuteAsync(IJobExecutionContext context);
    }
}
