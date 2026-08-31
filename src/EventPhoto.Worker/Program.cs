using EventPhoto.Application.Common.Interfaces;
using EventPhoto.Application.Extensions;
using EventPhoto.Infrastructure.Extensions;
using EventPhoto.Worker.Extensions;
using EventPhoto.Worker.Services;
using Serilog;

var builder = Host.CreateApplicationBuilder(args);
builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true);

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .CreateLogger();

builder.Logging.ClearProviders();
builder.Services.AddWindowsService(options =>
{
    options.ServiceName = "PixBridge Worker";
});
builder.Services.AddSerilog();
builder.Services.AddHttpClient();
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddWorkerServices();
builder.Services.AddSingleton<IPhotoNotificationService, NoOpPhotoNotificationService>();
builder.Services.AddSingleton<IFaceNotificationService, NoOpFaceNotificationService>();

// Correlation and user context — required by LoggingBehavior in the MediatR pipeline.
// Worker has no HTTP context: NullCurrentUserService returns null for all identity properties,
// and WorkerCorrelationIdProvider starts as "unknown" until a job dispatcher calls Set("JOB-{id}").
builder.Services.AddScoped<ICorrelationIdProvider, WorkerCorrelationIdProvider>();
builder.Services.AddScoped<ICurrentUserService, NullCurrentUserService>();

var host = builder.Build();
await host.RunAsync();
