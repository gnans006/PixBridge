namespace EventPhoto.Contracts.Responses.Subscription;

/// <summary>
/// Describes the availability status of a single feature for the current subscription.
/// </summary>
public sealed record FeatureStatusItem(
    string Key,
    string Label,
    bool IsAvailable,
    bool IsOperationallyEnabled,
    string? UnavailableReason,
    string? UpgradeHint);

/// <summary>
/// Full feature availability matrix returned by <c>GET /api/subscription/features</c>.
/// </summary>
public sealed record FeatureStatusResponse(
    string Plan,
    string State,
    bool IsOperational,
    int? DaysRemaining,
    int MaxEvents,
    int MaxUsersPerStudio,
    int CurrentEventCount,
    int CurrentUserCount,
    IReadOnlyList<FeatureStatusItem> Features);
