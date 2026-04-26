using MassTransit;
using Microsoft.OpenApi.Models;
using System;
using TorrentManager.Application.DependencyInjection;
using TorrentManager.Data.EF.Context;
using TorrentManager.Data.EF.DependencyInjection;
using TorrentManager.Infra.AMQP.Configuration;
using TorrentManager.Infra.AMQP.DependencyInjection;
using TorrentManager.Infra.AMQP.Publishers;
using TorrentManager.Infra.EntityFramework.DependencyInjection;
using TorrentManager.Infra.QBitTorrent.DependencyInjection;


var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production";

var externalConfig = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.{environment}.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables()
    .AddCommandLine(args)
    .Build();

var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    Args = args,
    EnvironmentName = environment
});

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo()
    {
        Version = "v1",
        Title = "TorrentManager.Api",
        Description = "Api de Torrent"
    });
});
builder.Services.AddApplicationServices();
builder.Services.AddRepositoryServices();
builder.Services.AddEntityFrameworkInfrastructure<AppDbContext>(builder.Configuration);
builder.Services.AddQBitTorrentClient(options =>
{
    options.BaseAddress = builder.Configuration["QBitTorrent:BaseAddress"];
    options.Username = builder.Configuration["QBitTorrent:Username"];
    options.Password = builder.Configuration["QBitTorrent:Password"];
});
builder.Services.AddAmqpPublisher(builder.Configuration);

builder.Services.AddHttpContextAccessor();

builder.WebHost.UseUrls("http://0.0.0.0:8081");

builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenAnyIP(8081);
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        policy => policy.WithOrigins("https://seu-frontend.com")
                        .AllowAnyHeader()
                        .AllowAnyMethod());
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwaggerUI();
    app.UseSwagger();
}

app.UseAuthorization();

app.MapControllers();

app.UseCors("CorsPolicy");
app.UseCors("AllowFrontend");

app.Run();
