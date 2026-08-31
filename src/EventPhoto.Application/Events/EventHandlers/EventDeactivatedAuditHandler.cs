using EventPhoto.Application.Common.Interfaces;
using EventPhoto.Domain.Entities;
using EventPhoto.Domain.Events;
using MediatR;

namespace EventPhoto.Application.Events.EventHandlers;

/// <summary>
/// Writes an audit log entry when a photography event is deactivated.
/// </summary>
public sealed class EventDeactivatedAuditHandler(IAuditService auditService)
    : INotificationHandler<EventDeactivatedEvent>
{
    public async Task Handle(EventDeactivatedEvent notification, CancellationToken cancellationToken) =>
        await auditService.LogAsync(
            AuditAction.Deactivated, "Event",
            "Event was deactivated — no longer accepting new photos.",
            entityId: notification.EventId.ToString(),
            cancellationToken: cancellationToken);
}
