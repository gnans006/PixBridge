using EventPhoto.Application.Common.Interfaces;
using EventPhoto.Domain.Entities;
using EventPhoto.Domain.Events;
using MediatR;

namespace EventPhoto.Application.Photos.EventHandlers;

/// <summary>
/// Writes an audit log entry when a new photo is detected and registered.
/// </summary>
public sealed class PhotoCreatedAuditHandler(IAuditService auditService)
    : INotificationHandler<PhotoCreatedEvent>
{
    public async Task Handle(PhotoCreatedEvent notification, CancellationToken cancellationToken) =>
        await auditService.LogAsync(
            AuditAction.Created, "Photo",
            $"Photo '{notification.FileName}' was registered for event {notification.EventId}.",
            entityId: notification.PhotoId.ToString(),
            cancellationToken: cancellationToken);
}
