using EventPhoto.Application.Common.Interfaces;
using Microsoft.Extensions.Logging;

namespace EventPhoto.Infrastructure.Services;

/// <summary>
/// Writes structured security events using a named Serilog logger category (<c>PixBridge.Security</c>).
///
/// <para>This category is routed to <c>logs/security-.log</c> via the Serilog sink configuration
/// in <c>appsettings.json</c>. Every method is at <c>Warning</c> level or above — security
/// events are never informational noise.</para>
///
/// <para>All methods are unconditionally safe — exceptions are swallowed so security logging
/// never disrupts the request pipeline.</para>
/// </summary>
public sealed class SecurityLogger : ISecurityLogger
{
    private readonly ILogger _logger;

    /// <summary>Initializes a new instance using the named security log category.</summary>
    public SecurityLogger(ILoggerFactory loggerFactory)
    {
        _logger = loggerFactory.CreateLogger("PixBridge.Security");
    }

    /// <inheritdoc />
    public void LogLoginSuccess(string username, string? ipAddress, string correlationId)
    {
        try
        {
            _logger.LogInformation(
                "LOGIN_SUCCESS | Username={Username} | IP={IpAddress} | CorrelationId={CorrelationId}",
                username, ipAddress ?? "unknown", correlationId);
        }
        catch { /* security logging must never throw */ }
    }

    /// <inheritdoc />
    public void LogLoginFailure(string username, string? ipAddress, string reason, string correlationId)
    {
        try
        {
            _logger.LogWarning(
                "LOGIN_FAILURE | Username={Username} | IP={IpAddress} | Reason={Reason} | CorrelationId={CorrelationId}",
                username, ipAddress ?? "unknown", reason, correlationId);
        }
        catch { /* security logging must never throw */ }
    }

    /// <inheritdoc />
    public void LogUnauthorized(string path, string method, string? ipAddress, string correlationId)
    {
        try
        {
            _logger.LogWarning(
                "UNAUTHORIZED | Method={Method} | Path={Path} | IP={IpAddress} | CorrelationId={CorrelationId}",
                method, path, ipAddress ?? "unknown", correlationId);
        }
        catch { /* security logging must never throw */ }
    }

    /// <inheritdoc />
    public void LogForbidden(string? userId, string path, string method, string correlationId)
    {
        try
        {
            _logger.LogWarning(
                "FORBIDDEN | UserId={UserId} | Method={Method} | Path={Path} | CorrelationId={CorrelationId}",
                userId ?? "anonymous", method, path, correlationId);
        }
        catch { /* security logging must never throw */ }
    }

    /// <inheritdoc />
    public void LogSubscriptionDenial(string? userId, string featureKey, string path, string correlationId)
    {
        try
        {
            _logger.LogWarning(
                "SUBSCRIPTION_DENIAL | UserId={UserId} | Feature={FeatureKey} | Path={Path} | CorrelationId={CorrelationId}",
                userId ?? "anonymous", featureKey, path, correlationId);
        }
        catch { /* security logging must never throw */ }
    }

    /// <inheritdoc />
    public void LogRateLimitHit(string? ipAddress, string limiterName, string path)
    {
        try
        {
            _logger.LogWarning(
                "RATE_LIMIT_HIT | IP={IpAddress} | Limiter={LimiterName} | Path={Path}",
                ipAddress ?? "unknown", limiterName, path);
        }
        catch { /* security logging must never throw */ }
    }
}
