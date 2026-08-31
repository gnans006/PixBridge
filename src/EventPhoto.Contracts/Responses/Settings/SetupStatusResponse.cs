namespace EventPhoto.Contracts.Responses.Settings;

/// <summary>
/// Returned by <c>GET /api/settings/setup-status</c>.
/// Drives the first-run wizard and setup health banner on the client.
/// </summary>
public sealed record SetupStatusResponse(
    bool IsSetupComplete,
    bool IsPasswordChanged,
    bool HasStudioName,
    bool HasLogoUploaded,
    bool HasStoragePath,
    bool HasLicenseActivated,
    int CompletedRequiredSteps,
    int TotalRequiredSteps);
