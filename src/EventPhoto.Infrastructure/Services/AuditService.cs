using EventPhoto.Application.Common.Interfaces;
using EventPhoto.Domain.Entities;
using EventPhoto.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace EventPhoto.Infrastructure.Services;

/// <summary>
/// Writes audit entries through the repository and saves immediately.
/// Correlation ID is automatically sourced from <see cref="ICorrelationIdProvider"/>
/// so callers never need to pass it explicitly.
/// Audit failures are swallowed and logged — they must never disrupt the calling request.
/// </summary>
public sealed class AuditService(
    IAuditLogRepository auditLogRepository,
    IUnitOfWork unitOfWork,
    ICorrelationIdProvider correlationIdProvider,
    ILogger<AuditService> logger) : IAuditService
{
    public async Task LogAsync(
        string action,
        string entityType,
        string description,
        Guid? userId = null,
        string? actorName = null,
        string? entityId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var entry = AuditLog.Create(
                action, entityType, description,
                userId, actorName, entityId,
                correlationId: correlationIdProvider.CorrelationId);

            await auditLogRepository.AddAsync(entry, cancellationToken);
            await unitOfWork.SaveAuditAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            // Audit failure must never propagate — log and continue
            logger.LogError(ex,
                "Failed to write audit log | Action={Action} | EntityType={EntityType} | CorrelationId={CorrelationId}",
                action, entityType, correlationIdProvider.CorrelationId);
        }
    }
}
