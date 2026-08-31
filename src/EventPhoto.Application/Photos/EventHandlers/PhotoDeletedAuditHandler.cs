using EventPhoto.Application.Common.Interfaces;
using EventPhoto.Domain.Entities;
using EventPhoto.Domain.Events;
using MediatR;

namespace EventPhoto.Application.Photos.EventHandlers;

/// <summary>
/// Writes an audit log entry when a photo is soft-deleted.
/// </summary>
public sealed class PhotoDeletedAuditHandler(IAuditService auditService)
    : INotificationHandler<PhotoDeletedEvent>
{
    public async Task Handle(PhotoDeletedEvent notification, CancellationToken cancellationToken) =>
        await auditService.LogAsync(
            AuditAction.Deleted, "Photo",
            $"Photo was deleted from event {notification.EventId}.",
            entityId: notification.PhotoId.ToString(),
            cancellationToken: cancellationToken);
}
