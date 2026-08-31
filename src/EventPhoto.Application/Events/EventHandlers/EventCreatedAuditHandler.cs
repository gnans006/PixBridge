using EventPhoto.Application.Common.Interfaces;
using EventPhoto.Domain.Entities;
using EventPhoto.Domain.Events;
using MediatR;

namespace EventPhoto.Application.Events.EventHandlers;

/// <summary>
/// Writes an audit log entry when a new photography event is created.
/// </summary>
public sealed class EventCreatedAuditHandler(IAuditService auditService)
    : INotificationHandler<EventCreatedEvent>
{
    public async Task Handle(EventCreatedEvent notification, CancellationToken cancellationToken) =>
        await auditService.LogAsync(
            AuditAction.Created, "Event",
            $"Event '{notification.EventName}' was created.",
            entityId: notification.EventId.ToString(),
            cancellationToken: cancellationToken);
}
