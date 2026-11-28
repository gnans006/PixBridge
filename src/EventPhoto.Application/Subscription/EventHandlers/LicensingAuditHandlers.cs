using EventPhoto.Application.Common.Interfaces;
using EventPhoto.Domain.Entities;
using EventPhoto.Domain.Events.Licensing;
using MediatR;

namespace EventPhoto.Application.Subscription.EventHandlers;

/// <summary>Writes an audit log entry when a trial subscription is started.</summary>
public sealed class TrialStartedAuditHandler(IAuditService auditService)
    : INotificationHandler<TrialStartedEvent>
{
    public async Task Handle(TrialStartedEvent notification, CancellationToken cancellationToken) =>
        await auditService.LogAsync(
            AuditAction.TrialStarted, "Subscription",
            $"Trial subscription started. Duration: {notification.DurationDays} days. Expires: {notification.ExpiresAt:yyyy-MM-dd}.",
            entityId: notification.SubscriptionId.ToString(),
            cancellationToken: cancellationToken);
}

/// <summary>Writes an audit log entry when a commercial license is activated.</summary>
public sealed class LicenseActivatedAuditHandler(IAuditService auditService)
    : INotificationHandler<LicenseActivatedEvent>
{
    public async Task Handle(LicenseActivatedEvent notification, CancellationToken cancellationToken) =>
        await auditService.LogAsync(
            AuditAction.LicenseActivated, "Subscription",
            $"License activated. Plan: {notification.Plan}. Duration: {notification.DurationDays} days. " +
            $"Studio: {notification.StudioEmail}. Expires: {notification.ExpiresAt:yyyy-MM-dd}.",
            entityId: notification.SubscriptionId.ToString(),
            cancellationToken: cancellationToken);
}

/// <summary>Writes an audit log entry when the trial is extended.</summary>
public sealed class TrialExtendedAuditHandler(IAuditService auditService)
    : INotificationHandler<TrialExtendedEvent>
{
    public async Task Handle(TrialExtendedEvent notification, CancellationToken cancellationToken) =>
        await auditService.LogAsync(
            AuditAction.TrialExtended, "Subscription",
            $"Trial extended. New expiry: {notification.NewExpiresAt:yyyy-MM-dd}. Total duration: {notification.TotalDurationDays} days.",
            entityId: notification.SubscriptionId.ToString(),
            cancellationToken: cancellationToken);
}

/// <summary>Writes an audit log entry when the subscription expires.</summary>
public sealed class SubscriptionExpiredAuditHandler(IAuditService auditService)
    : INotificationHandler<SubscriptionExpiredEvent>
{
    public async Task Handle(SubscriptionExpiredEvent notification, CancellationToken cancellationToken) =>
        await auditService.LogAsync(
            AuditAction.SubscriptionExpired, "Subscription",
            $"Subscription expired. Plan: {notification.Plan}.",
            entityId: notification.SubscriptionId.ToString(),
            cancellationToken: cancellationToken);
}

/// <summary>Writes an audit log entry when the subscription enters the grace period.</summary>
public sealed class SubscriptionEnteredGracePeriodAuditHandler(IAuditService auditService)
    : INotificationHandler<SubscriptionEnteredGracePeriodEvent>
{
    public async Task Handle(SubscriptionEnteredGracePeriodEvent notification, CancellationToken cancellationToken) =>
        await auditService.LogAsync(
            AuditAction.SubscriptionGracePeriod, "Subscription",
            $"Subscription entered grace period. Days remaining in grace: {notification.DaysRemaining}.",
            entityId: notification.SubscriptionId.ToString(),
            cancellationToken: cancellationToken);
}

/// <summary>Writes an audit log entry when a clock rollback is detected.</summary>
public sealed class ClockRollbackDetectedAuditHandler(IAuditService auditService)
    : INotificationHandler<ClockRollbackDetectedEvent>
{
    public async Task Handle(ClockRollbackDetectedEvent notification, CancellationToken cancellationToken) =>
        await auditService.LogAsync(
            AuditAction.ClockRollbackDetected, "Subscription",
            $"Clock rollback detected. Current UTC: {notification.CurrentClockUtc:O}. " +
            $"Last validated: {notification.LastValidatedAtUtc:O}. Delta: {notification.DeltaHours:N1} hours.",
            entityId: notification.SubscriptionId.ToString(),
            cancellationToken: cancellationToken);
}

/// <summary>Writes an audit log entry when the machine fingerprint changes.</summary>
public sealed class MachineFingerprintChangedAuditHandler(IAuditService auditService)
    : INotificationHandler<MachineFingerprintChangedEvent>
{
    public async Task Handle(MachineFingerprintChangedEvent notification, CancellationToken cancellationToken) =>
        await auditService.LogAsync(
            AuditAction.MachineFingerprintChanged, "Subscription",
            "Machine fingerprint changed — possible database migration to a different machine. " +
            "This is a warning only; the subscription continues to operate.",
            entityId: notification.InstallationId.ToString(),
            cancellationToken: cancellationToken);
}

/// <summary>Writes an audit log entry when the license integrity hash does not match.</summary>
public sealed class LicenseIntegrityMismatchAuditHandler(IAuditService auditService)
    : INotificationHandler<LicenseIntegrityMismatchEvent>
{
    public async Task Handle(LicenseIntegrityMismatchEvent notification, CancellationToken cancellationToken) =>
        await auditService.LogAsync(
            AuditAction.LicenseIntegrityMismatch, "Subscription",
            "License integrity hash mismatch detected — possible direct database modification. " +
            "This is a warning only; the subscription continues to operate. " +
            "Please contact support for diagnostics.",
            entityId: notification.SubscriptionId.ToString(),
            cancellationToken: cancellationToken);
}

/// <summary>Writes an audit log entry when a bound subscription is running on a different installation
/// than the one it was activated on — a strong signal of a copied/moved database.</summary>
public sealed class SubscriptionInstallationMismatchAuditHandler(IAuditService auditService)
    : INotificationHandler<SubscriptionInstallationMismatchEvent>
{
    public async Task Handle(SubscriptionInstallationMismatchEvent notification, CancellationToken cancellationToken) =>
        await auditService.LogAsync(
            AuditAction.SubscriptionInstallationMismatch, "Subscription",
            $"Subscription was activated for installation {notification.ExpectedInstallationId} but is " +
            $"currently running on installation {notification.ActualInstallationId} — possible database " +
            "copy to a different machine. This is a warning only; the subscription continues to operate. " +
            "Please contact support for diagnostics.",
            entityId: notification.SubscriptionId.ToString(),
            cancellationToken: cancellationToken);
}

