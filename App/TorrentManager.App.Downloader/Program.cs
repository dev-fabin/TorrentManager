using TorrentManager.App.Downloader;
using TorrentManager.App.Downloader.Jobs;
using TorrentManager.Application.DependencyInjection;
using TorrentManager.Data.EF.Context;
using TorrentManager.Data.EF.DependencyInjection;
using TorrentManager.Infra.AMQP.DependencyInjection;
using TorrentManager.Infra.EntityFramework.DependencyInjection;
using TorrentManager.Infra.QBitTorrent.DependencyInjection;
using TorrentManager.Infra.Quartz.Extensions;

var environment = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") ?? "Production";

var externalConfig = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.{environment}.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables()
    .AddCommandLine(args)
    .Build();

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Worker>();
builder.Services.AddAmqpMessaging(builder.Configuration);
builder.Services.AddScoped<CheckTorrentsJob>();
builder.Services.AddQBitTorrentClient(options =>
{
    options.BaseAddress = builder.Configuration["QBitTorrent:BaseAddress"];
    options.Username = builder.Configuration["QBitTorrent:Username"];
    options.Password = builder.Configuration["QBitTorrent:Password"];
});
builder.Services.AddApplicationServices();
builder.Services.AddRepositoryServices();
builder.Services.AddEntityFrameworkInfrastructure<AppDbContext>(builder.Configuration);
builder.Services.AddQuartzScheduler(builder.Configuration);
var host = builder.Build();
host.Run();
