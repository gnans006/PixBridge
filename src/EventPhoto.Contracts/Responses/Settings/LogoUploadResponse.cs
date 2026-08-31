namespace EventPhoto.Contracts.Responses.Settings;

/// <summary>
/// Response returned after a successful studio logo upload.
/// </summary>
/// <param name="LogoPath">Absolute server-side path where the logo was saved.</param>
/// <param name="PreviewUrl">Relative URL the browser can use to display the uploaded logo immediately.</param>
public sealed record LogoUploadResponse(string LogoPath, string PreviewUrl);
