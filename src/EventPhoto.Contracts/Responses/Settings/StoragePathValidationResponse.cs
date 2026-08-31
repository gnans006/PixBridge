namespace EventPhoto.Contracts.Responses.Settings;

/// <summary>
/// Returned by <c>POST /api/settings/validate-storage-path</c>.
/// Reports whether the supplied path is usable for photo storage.
/// </summary>
public sealed record StoragePathValidationResponse(
    bool IsValid,
    bool Exists,
    bool IsWritable,
    bool WasCreated,
    double FreeSpaceGb,
    string? WarningMessage,
    string? ErrorMessage);
