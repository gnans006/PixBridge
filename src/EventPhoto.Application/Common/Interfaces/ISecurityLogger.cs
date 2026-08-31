namespace EventPhoto.Application.Common.Interfaces;

/// <summary>
/// Writes structured security events to the dedicated security log category (<c>PixBridge.Security</c>).
/// All methods are fire-and-forget — they must never throw.
/// </summary>
public interface ISecurityLogger
{
    /// <summary>Logs a successful authentication.</summary>
    void LogLoginSuccess(string username, string? ipAddress, string correlationId);

    /// <summary>Logs a failed authentication attempt.</summary>
    void LogLoginFailure(string username, string? ipAddress, string reason, string correlationId);

    /// <summary>Logs an unauthenticated access attempt (401).</summary>
    void LogUnauthorized(string path, string method, string? ipAddress, string correlationId);

    /// <summary>Logs an authorisation denial (403).</summary>
    void LogForbidden(string? userId, string path, string method, string correlationId);

    /// <summary>Logs a subscription enforcement denial (402).</summary>
    void LogSubscriptionDenial(string? userId, string featureKey, string path, string correlationId);

    /// <summary>Logs a rate limit rejection (429).</summary>
    void LogRateLimitHit(string? ipAddress, string limiterName, string path);
}
