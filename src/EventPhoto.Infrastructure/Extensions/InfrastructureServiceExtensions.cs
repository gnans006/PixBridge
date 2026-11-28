using EventPhoto.Application.Common.Interfaces;
using EventPhoto.Domain.Interfaces;
using EventPhoto.Infrastructure.Persistence;
using EventPhoto.Infrastructure.Persistence.Repositories;
using EventPhoto.Infrastructure.Services;
using EventPhoto.Infrastructure.Services.Auth;
using EventPhoto.Infrastructure.Services.Caching;
using EventPhoto.Infrastructure.Services.FaceRecognition;
using EventPhoto.Infrastructure.Services.FileSystem;
using EventPhoto.Infrastructure.Services.Licensing;
using EventPhoto.Infrastructure.Services.Network;
using EventPhoto.Infrastructure.Services.QrCode;
using EventPhoto.Infrastructure.Services.Subscription;
using EventPhoto.Infrastructure.Services.Thumbnails;
using EventPhoto.Infrastructure.Services.Watermark;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Pgvector.EntityFrameworkCore;
using Polly;
using Polly.Extensions.Http;

namespace EventPhoto.Infrastructure.Extensions;

/// <summary>DI registration extensions for the Infrastructure layer.</summary>
public static class InfrastructureServiceExtensions
{
    /// <summary>Registers the PostgreSQL DbContext, repositories, and all infrastructure services.</summary>
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("DefaultConnection"),
                npgsql =>
                {
                    npgsql.MigrationsAssembly(typeof(InfrastructureServiceExtensions).Assembly.GetName().Name);
                    npgsql.UseVector();  // enable pgvector support
                }));

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Existing repositories
        services.AddScoped<IEventRepository, EventRepository>();
        services.AddScoped<IPhotoRepository, PhotoRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IDownloadLogRepository, DownloadLogRepository>();
        services.AddScoped<ISystemSettingRepository, SystemSettingRepository>();

        // Face Recognition repositories (legacy + new)
        services.AddScoped<IFaceEmbeddingRepository, FaceEmbeddingRepository>();
        services.AddScoped<IGuestFaceSessionRepository, GuestFaceSessionRepository>();
        services.AddScoped<IPhotoMatchRepository, PhotoMatchRepository>();

        // AI Discovery Engine repositories
        services.AddScoped<IFaceProcessingJobRepository, FaceProcessingJobRepository>();
        services.AddScoped<IFaceClusterRepository, FaceClusterRepository>();
        services.AddScoped<IAiSearchAnalyticsRepository, AiSearchAnalyticsRepository>();

        // Watermark repository
        services.AddScoped<IWatermarkConfigurationRepository, WatermarkConfigurationRepository>();

        // Application settings repository
        services.AddScoped<IApplicationSettingsRepository, ApplicationSettingsRepository>();

        // Phase 4 — Guest Experience
        services.AddScoped<IGuestUploadRepository, GuestUploadRepository>();

        // Phase 5 — Subscription Engine
        services.AddScoped<ISubscriptionRepository, SubscriptionRepository>();
        services.AddScoped<IFeatureManager, FeatureManager>();

        // Licensing Foundation
        services.AddScoped<IInstallationRegistryRepository, InstallationRegistryRepository>();
        services.AddSingleton<IFingerprintService, FingerprintService>();
        services.AddSingleton<ILicenseKeyService, EcdsaLicenseKeyService>();

        // Existing services
        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<IThumbnailService, ThumbnailService>();
        services.AddScoped<IQrCodeService, QrCodeService>();
        services.AddScoped<IFileStorageService, FileStorageService>();
        services.AddScoped<IPathValidationService, PathValidationService>();
        services.AddTransient<IFileService, EventPhoto.Infrastructure.Services.FileSystem.FileService>();

        // Watermark service
        services.AddScoped<IWatermarkService, WatermarkService>();

        // Logo storage — singleton: reads config once, manages a single branding folder
        services.AddSingleton<ILogoStorageService, LogoStorageService>();

        // Watermark cache — singleton: holds only filesystem paths + per-event semaphores
        services.Configure<WatermarkCacheOptions>(configuration.GetSection(WatermarkCacheOptions.Section));
        services.AddSingleton<IWatermarkCacheService, WatermarkCacheService>();

        // Event download-restriction flag cache — avoids loading the full event row
        // on every photo thumbnail/view/download request (see PhotosController).
        services.AddMemoryCache();
        services.AddSingleton<IEventRestrictionCacheService, EventRestrictionCacheService>();
        services.AddSingleton<IUserTokenVersionCacheService, UserTokenVersionCacheService>();

        // AI Discovery Engine services
        services.AddScoped<IFaceQualityService, FaceQualityService>();

        // Network & URL services
        services.AddSingleton<INetworkInformationService, NetworkInformationService>();
        services.AddSingleton<IDeploymentInfoService, DeploymentInfoService>();
        services.AddSingleton<IUrlGenerationService, UrlGenerationService>();
        services.AddScoped<IAiServiceHealthChecker, AiServiceHealthChecker>();
        services.AddScoped<IUrlReachabilityService, UrlReachabilityService>();

        // Named HTTP client for URL reachability tests
        services.AddHttpClient("UrlValidation", client =>
        {
            client.Timeout = TimeSpan.FromSeconds(10);
        });

        // Face Recognition HTTP client with retry + circuit-breaker
        var faceRecognitionBaseUrl = configuration["FaceRecognition:BaseUrl"] ?? "http://localhost:8080";

        services.AddHttpClient("FaceRecognition", client =>
        {
            client.BaseAddress = new Uri(faceRecognitionBaseUrl);
            client.Timeout = TimeSpan.FromSeconds(30);
        })
        .AddPolicyHandler(GetRetryPolicy())
        .AddPolicyHandler(GetCircuitBreakerPolicy());

        // Lightweight health-check client — no Polly, short timeout for live status checks
        services.AddHttpClient("FaceRecognitionHealth", client =>
        {
            client.BaseAddress = new Uri(faceRecognitionBaseUrl);
            client.Timeout = TimeSpan.FromSeconds(4);
        });

        services.AddScoped<IFaceRecognitionService, FaceRecognitionService>();

        // Audit logging
        services.AddScoped<IAuditLogRepository, AuditLogRepository>();
        services.AddScoped<IAuditService, EventPhoto.Infrastructure.Services.AuditService>();
        services.AddScoped<ISecurityLogger, EventPhoto.Infrastructure.Services.SecurityLogger>();

        // Password recovery
        services.AddScoped<IPasswordResetTokenRepository, PasswordResetTokenRepository>();
        services.AddScoped<IPasswordResetTokenService, EventPhoto.Infrastructure.Services.Auth.PasswordResetTokenService>();
        services.Configure<EventPhoto.Infrastructure.Services.Email.EmailSettings>(
            configuration.GetSection(EventPhoto.Infrastructure.Services.Email.EmailSettings.Section));
        services.AddScoped<IEmailService, EventPhoto.Infrastructure.Services.Email.SmtpEmailService>();

        return services;
    }

    private static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy()
        => HttpPolicyExtensions
            .HandleTransientHttpError()
            .WaitAndRetryAsync(
                retryCount: 3,
                sleepDurationProvider: retryAttempt =>
                    TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)));  // 2s, 4s, 8s

    private static IAsyncPolicy<HttpResponseMessage> GetCircuitBreakerPolicy()
        => HttpPolicyExtensions
            .HandleTransientHttpError()
            .CircuitBreakerAsync(
                handledEventsAllowedBeforeBreaking: 5,
                durationOfBreak: TimeSpan.FromSeconds(30));
}

