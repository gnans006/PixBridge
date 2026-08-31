namespace EventPhoto.Contracts.Requests.Settings;

/// <summary>Request body for <c>POST /api/settings/validate-storage-path</c>.</summary>
public sealed record ValidateStoragePathRequest(string Path);
