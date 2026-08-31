using EventPhoto.Application.Common.Interfaces;
using EventPhoto.Application.Common.Models;
using EventPhoto.Contracts.Responses.Subscription;
using EventPhoto.Domain.Common;
using EventPhoto.Domain.Interfaces;
using MediatR;

namespace EventPhoto.Application.Subscription.Queries;

/// <summary>
/// Returns the full feature availability matrix for the current subscription,
/// including per-feature allow/deny status and usage counts.
/// Used by the frontend to render dynamic plan feature lists.
/// </summary>
public sealed record GetFeatureStatusQuery : IRequest<Result<FeatureStatusResponse>>;

/// <summary>Handles <see cref="GetFeatureStatusQuery"/>.</summary>
public sealed class GetFeatureStatusQueryHandler(
    ISubscriptionRepository subscriptionRepository,
    IFeatureManager featureManager,
    IEventRepository eventRepository,
    IUserRepository userRepository)
    : IRequestHandler<GetFeatureStatusQuery, Result<FeatureStatusResponse>>
{
    // Feature definitions: key, display label, upgrade hint (null = available on all plans)
    private static readonly (string Key, string Label, string? UpgradeHint)[] FeatureDefinitions =
    [
        (FeatureKey.Events,              "Events",                 "Upgrade to Professional or Premium for unlimited events"),
        (FeatureKey.Users,               "Studio Users",           "Upgrade to Professional for up to 10 users, or Premium for unlimited"),
        (FeatureKey.FaceSearchSessions,  "Find My Photos™",        null),
        (FeatureKey.GuestUploadSessions, "Guest Uploads",          "Upgrade to Professional or Premium to enable guest uploads"),
        (FeatureKey.Branding,            "Studio Branding",        null),
        (FeatureKey.AiStudio,            "AI Studio",              null),
        (FeatureKey.DeploymentCenter,    "Deployment Center",      null),
        (FeatureKey.GuestMemories,       "Guest Memories",         "Upgrade to Professional or Premium to enable Guest Memories"),
    ];

    /// <inheritdoc />
    public async Task<Result<FeatureStatusResponse>> Handle(
        GetFeatureStatusQuery request,
        CancellationToken cancellationToken)
    {
        var sub = await subscriptionRepository.GetOrCreateTrialAsync(cancellationToken);
        var currentEvents = await eventRepository.CountAllAsync(cancellationToken);
        var currentUsers  = await userRepository.CountActiveAsync(cancellationToken);

        var featureItems = new List<FeatureStatusItem>(FeatureDefinitions.Length);

        foreach (var (key, label, upgradeHint) in FeatureDefinitions)
        {
            var check = await featureManager.CheckFeatureAsync(key, cancellationToken);
            featureItems.Add(new FeatureStatusItem(
                Key: key,
                Label: label,
                IsAvailable: check.IsAllowed,
                IsOperationallyEnabled: check.IsAllowed || check.DenialCode != FeatureDenialCode.FeatureDisabled,
                UnavailableReason: check.IsAllowed ? null : check.Reason,
                UpgradeHint: check.IsAllowed ? null : upgradeHint));
        }

        var response = new FeatureStatusResponse(
            Plan: sub.Plan.ToString(),
            State: sub.State.ToString(),
            IsOperational: sub.IsOperational,
            DaysRemaining: sub.DaysRemaining,
            MaxEvents: sub.MaxEvents,
            MaxUsersPerStudio: sub.MaxUsersPerStudio,
            CurrentEventCount: currentEvents,
            CurrentUserCount: currentUsers,
            Features: featureItems.AsReadOnly());

        return Result.Success(response);
    }
}
