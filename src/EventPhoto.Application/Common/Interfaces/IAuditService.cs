namespace EventPhoto.Application.Common.Interfaces;

/// <summary>
/// Service for recording audit trail entries from Application handlers.
/// Correlation ID is automatically injected from <see cref="ICorrelationIdProvider"/>.
/// </summary>
public interface IAuditService
{
    Task LogAsync(
        string action,
        string entityType,
        string description,
        Guid? userId = null,
        string? actorName = null,
        string? entityId = null,
        CancellationToken cancellationToken = default);
}
