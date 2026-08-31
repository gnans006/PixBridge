namespace EventPhoto.Contracts.Requests.Settings;

/// <summary>Request body for <c>PUT /api/settings/storage-paths</c>.</summary>
public sealed record SaveStoragePathsRequest(
    string PhotoStoragePath,
    string? CacheStoragePath);
