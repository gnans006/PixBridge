using EventPhoto.Api.Extensions;
using EventPhoto.Api.Hubs;
using EventPhoto.Api.Middleware;
using EventPhoto.Api.Services;
using EventPhoto.Application.Common.Interfaces;
using EventPhoto.Application.Extensions;
using EventPhoto.Domain.Interfaces;
using EventPhoto.Infrastructure.Extensions;
using EventPhoto.Infrastructure.Persistence;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.RateLimiting;
using Serilog;
using System.Threading.RateLimiting;
using EventPhoto.Infrastructure.Services;
var builder = WebApplication.CreateBuilder(args);
builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true);

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .Enrich.WithProperty("Application", "PixBridge")
    // Route PixBridge.Security category to dedicated security log file.
    // Filter.ByIncludingOnly with a predicate requires no extra NuGet packages.
    .WriteTo.Logger(lc => lc
        .Filter.ByIncludingOnly(e =>
            e.Properties.TryGetValue("SourceContext", out var sc) &&
            sc.ToString().Contains("PixBridge.Security"))
        .WriteTo.File(
            path: "logs/security-.log",
            rollingInterval: Serilog.RollingInterval.Day,
            retainedFileCountLimit: 30,
            outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {CorrelationId} {Message:lj} {Properties:j}{NewLine}{Exception}"))
    .CreateLogger();

builder.Host.UseWindowsService(options =>
{
    options.ServiceName = "PixBridge API";
});

builder.Host.UseSerilog();

builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddSignalR();
builder.Services.AddScoped<IPhotoNotificationService, PhotoNotificationService>();
builder.Services.AddScoped<IFaceNotificationService, FaceNotificationService>();

// Correlation and current user — consumed by GlobalExceptionMiddleware and LoggingBehavior
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICorrelationIdProvider, CorrelationIdProvider>();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
builder.Services.AddScoped<ISecurityLogger, SecurityLogger>();
builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddAuthorization(options =>
{
    // ── Studio Role Policies ──────────────────────────────────────────────
    // These accept both legacy (Admin/Viewer) and new (StudioOwner/StudioManager/Operator)
    // claim values so tokens issued before the migration continue to work.
    options.AddPolicy("OwnerOnly", policy =>
        policy.RequireRole("StudioOwner", "Admin"));

    options.AddPolicy("ManagerOrOwner", policy =>
        policy.RequireRole("StudioOwner", "StudioManager", "Admin"));

    options.AddPolicy("OperatorOrAbove", policy =>
        policy.RequireRole("StudioOwner", "StudioManager", "Operator", "Admin", "Viewer"));
});
builder.Services.AddControllers()
    .AddJsonOptions(opts =>
        opts.JsonSerializerOptions.Converters.Add(
            new System.Text.Json.Serialization.JsonStringEnumConverter()));
builder.Services.AddSwaggerWithJwt();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod());
});
builder.Services.AddResponseCaching();
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
    options.MimeTypes = Microsoft.AspNetCore.ResponseCompression.ResponseCompressionDefaults.MimeTypes.Concat(
        ["application/json", "text/plain", "application/javascript", "text/css"]);
});
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    // Log every rate limit rejection as a security event
    options.OnRejected = (context, _) =>
    {
        var securityLogger = context.HttpContext.RequestServices.GetService<ISecurityLogger>();
        var ip = context.HttpContext.Connection.RemoteIpAddress?.ToString();
        var path = context.HttpContext.Request.Path.ToString();
        // Derive limiter name from endpoint metadata when available
        var limiterName = context.HttpContext.Request.Path.StartsWithSegments("/api/auth/login")
            ? "login"
            : context.HttpContext.Request.Path.StartsWithSegments("/api/auth/forgot-password")
                ? "forgot-password"
                : context.HttpContext.Request.Path.StartsWithSegments("/api/auth/reset-password")
                    ? "reset-password"
                    : context.HttpContext.Request.Path.StartsWithSegments("/api/face-search")
                        ? "facesearch"
                        : "downloads";
        securityLogger?.LogRateLimitHit(ip, limiterName, path);
        return ValueTask.CompletedTask;
    };

    options.AddFixedWindowLimiter("downloads", limiterOptions =>
    {
        limiterOptions.PermitLimit = 30;
        limiterOptions.Window = TimeSpan.FromMinutes(1);
        limiterOptions.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        limiterOptions.QueueLimit = 5;
    });
    // Brute-force protection: max 5 login attempts per IP per minute
    options.AddFixedWindowLimiter("login", limiterOptions =>
    {
        limiterOptions.PermitLimit = 5;
        limiterOptions.Window = TimeSpan.FromMinutes(1);
        limiterOptions.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        limiterOptions.QueueLimit = 0;
    });
    // Face search selfie uploads: max 10 per IP per 2 minutes — guards against DoS/abuse
    options.AddFixedWindowLimiter("facesearch", limiterOptions =>
    {
        limiterOptions.PermitLimit = 10;
        limiterOptions.Window = TimeSpan.FromMinutes(2);
        limiterOptions.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        limiterOptions.QueueLimit = 0;
    });

    // Password recovery — partitioned per-IP (unlike the global limiters above) since these
    // endpoints are unauthenticated and a shared bucket would let one caller exhaust the
    // quota for every other guest/studio on the same deployment.
    // 20 requests/hour/IP guards against enumeration-by-volume and mailbomb abuse.
    options.AddPolicy("forgot-password", context =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 20,
                Window = TimeSpan.FromHours(1),
                QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                QueueLimit = 0,
            }));

    // 10 requests/hour/IP against the reset-password endpoint — bounds brute-force guessing
    // of a captured/partial token without needing to parse the request body in the partitioner.
    options.AddPolicy("reset-password", context =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 10,
                Window = TimeSpan.FromHours(1),
                QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                QueueLimit = 0,
            }));
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<AppDbContext>();
    var passwordHasher = services.GetRequiredService<IPasswordHasher>();
    var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger("DatabaseSeeder");
    var fingerprintService = services.GetService<EventPhoto.Application.Common.Interfaces.IFingerprintService>();
    var installationRepo = services.GetService<EventPhoto.Domain.Interfaces.IInstallationRegistryRepository>();
    var subscriptionRepo = services.GetService<EventPhoto.Domain.Interfaces.ISubscriptionRepository>();
    var publisher = services.GetService<MediatR.IPublisher>();
    var licenseKeyService = services.GetService<EventPhoto.Application.Common.Interfaces.ILicenseKeyService>();
    await AppDbContextSeeder.SeedAsync(context, passwordHasher, logger,
        fingerprintService, installationRepo, subscriptionRepo, publisher, licenseKeyService);

    // Auto-update ApplicationSettings.PublicBaseUrl and legacy app.serverUrl with current LAN IP.
    // Only updates when the stored URL uses a raw IP address (not a hostname like pixbridge.local).
    try
    {
        var startupLog = services.GetRequiredService<ILoggerFactory>().CreateLogger("Startup");
        var networkSvc = services.GetRequiredService<EventPhoto.Application.Common.Interfaces.INetworkInformationService>();
        var appSettingsRepo = services.GetRequiredService<EventPhoto.Domain.Interfaces.IApplicationSettingsRepository>();

        var appSettings = await appSettingsRepo.GetOrCreateDefaultAsync();
        var networkInfo = networkSvc.GetCurrentNetworkInformation(appSettings.ServerPort);

        // Also treat "localhost" and "127.0.0.1" as IP-based defaults that must be corrected
        // on fresh installs (IsIpBasedUrl only matches numeric IPs, not "localhost").
        var isLocalhostDefault =
            appSettings.PublicBaseUrl.Contains("localhost", StringComparison.OrdinalIgnoreCase) ||
            appSettings.PublicBaseUrl.Contains("127.0.0.1", StringComparison.OrdinalIgnoreCase);

        if (networkInfo.PrimaryIpAddress is not "127.0.0.1"
            && (networkSvc.IsIpBasedUrl(appSettings.PublicBaseUrl) || isLocalhostDefault))
        {
            // For localhost defaults, ReplaceIpInUrl won't match; build the URL manually instead.
            var newBaseUrl = isLocalhostDefault && !networkSvc.IsIpBasedUrl(appSettings.PublicBaseUrl)
                ? $"http://{networkInfo.PrimaryIpAddress}:{appSettings.ServerPort}"
                : networkSvc.ReplaceIpInUrl(appSettings.PublicBaseUrl, networkInfo.PrimaryIpAddress);
            if (newBaseUrl != appSettings.PublicBaseUrl)
            {
                var oldBaseUrl = appSettings.PublicBaseUrl;
                startupLog.LogInformation(
                    "IP changed — updating PublicBaseUrl from {Old} to {New}",
                    oldBaseUrl, newBaseUrl);

                appSettings.UpdatePublicBaseUrl(newBaseUrl);
                await appSettingsRepo.UpdateAsync(appSettings);

                // Keep legacy app.serverUrl in sync for backward compatibility
                var settingRepo = services.GetRequiredService<EventPhoto.Domain.Interfaces.ISystemSettingRepository>();
                var legacySetting = await settingRepo.GetByKeyAsync("app.serverUrl");
                if (legacySetting is not null)
                {
                    legacySetting.UpdateValue(newBaseUrl);
                    await settingRepo.UpdateAsync(legacySetting);
                }

                // Regenerate QR codes for all active events
                var eventRepo = services.GetRequiredService<IEventRepository>();
                var qrService = services.GetRequiredService<IQrCodeService>();
                var events = await eventRepo.GetAllAsync();

                foreach (var ev in events.Where(e => e.QrCodePath != null))
                {
                    var newGalleryUrl = ev.QrCodeUrl?.Replace(oldBaseUrl, newBaseUrl)
                                     ?? $"{newBaseUrl}/gallery/{ev.Id}";
                    await qrService.GenerateAsync(newGalleryUrl, ev.QrCodePath!, ev.Name);
                    ev.SetQrCode(ev.QrCodePath!, newGalleryUrl);
                    await eventRepo.UpdateAsync(ev);
                    startupLog.LogInformation(
                        "QR regenerated for event {Name} → {Url}", ev.Name, newGalleryUrl);
                }

                await context.SaveChangesAsync();
            }
        }
    }
    catch (Exception ex)
    {
        var startupLog = services.GetRequiredService<ILoggerFactory>().CreateLogger("Startup");
        startupLog.LogWarning(ex, "Could not auto-update PublicBaseUrl / regenerate QR codes");
    }
}

// ── Middleware pipeline ───────────────────────────────────────────────────────
// ORDER IS CRITICAL — do not reorder without reviewing the architecture doc.
// [1] CorrelationId must be first: pushes REQ-{GUID} into Serilog LogContext so
//     every subsequent log entry for this request includes the correlation ID.
// [2] Serilog request logging wraps the rest of the pipeline — logs final status.
// [3] GlobalException must be inside Serilog scope so exception responses are logged.
app.UseMiddleware<CorrelationIdMiddleware>();
app.UseSerilogRequestLogging();
app.UseMiddleware<GlobalExceptionMiddleware>();

// ── Reverse-proxy support ─────────────────────────────────────────────────────
// Required for Caddy, nginx, IIS ARR, and Cloudflare deployments so that
// X-Forwarded-Proto / X-Forwarded-For headers are trusted and forwarded correctly.
app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto,
    // Trust all proxies — restrict to known proxy IPs in production if needed
    KnownNetworks = { },
    KnownProxies  = { },
});

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "PixBridge API v1");
    options.DisplayRequestDuration();
});

app.UseCors();
app.UseResponseCompression();
app.UseResponseCaching();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapControllers();
app.MapHub<PhotoHub>("/hubs/photos");

var webRootPath = app.Environment.WebRootPath ?? Path.Combine(app.Environment.ContentRootPath, "wwwroot");
if (File.Exists(Path.Combine(webRootPath, "index.html")))
{
    app.MapFallbackToFile("index.html");
}

app.Run();
