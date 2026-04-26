using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TorrentManager.Infra.Quartz.Factory;
using TorrentManager.Infra.Quartz.Jobs;
using static Quartz.Logging.OperationName;
using QuartzOptions = TorrentManager.Infra.Quartz.Configuration.QuartzOptions;

namespace TorrentManager.Infra.Quartz.Extensions
{
    public static class QuartzSetupExtensions
    {
        public static IServiceCollection AddQuartzScheduler(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var options = new QuartzOptions();
            configuration.GetSection("Quartz").Bind(options);

            services.AddQuartz(q =>
            {
                foreach (var job in options.Jobs)
                {
                    var jobType = JobTypeResolver.Resolve(job.Type);

                    if (!typeof(IJob).IsAssignableFrom(jobType))
                        throw new InvalidOperationException(
                            $"Job {job.Type} must implement IJob");

                    Console.WriteLine(jobType.FullName);

                    var jobKey = new JobKey(job.Name);

                    q.AddJob(jobType, jobKey, j => j.WithDescription(job.Name));

                    // 🔥 Trigger
                    q.AddTrigger(t => t
                        .ForJob(jobKey)
                        .WithIdentity($"{job.Name}-trigger")
                        .WithCronSchedule(job.Cron));
                }
            });

            services.AddQuartzHostedService(opt =>
            {
                opt.WaitForJobsToComplete = true;
            });

            return services;
        }
    }
}
