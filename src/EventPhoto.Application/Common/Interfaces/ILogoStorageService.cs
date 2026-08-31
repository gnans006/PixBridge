namespace EventPhoto.Application.Common.Interfaces;

/// <summary>
/// Manages studio logo file storage.
/// Validates image magic bytes, writes atomically, and provides the preview path.
/// </summary>
public interface ILogoStorageService
{
    /// <summary>
    /// Validates and saves the uploaded logo bytes to disk atomically.
    /// </summary>
    /// <param name="fileBytes">Raw file bytes from the upload.</param>
    /// <param name="contentType">MIME type declared by the client (used as hint only — magic bytes are authoritative).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The absolute server path where the logo was saved.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the file is not a valid image (magic byte check failed).</exception>
    Task<string> SaveLogoAsync(byte[] fileBytes, string contentType, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the absolute server path of the current studio logo, or <see langword="null"/> if none has been uploaded.
    /// </summary>
    string? GetCurrentLogoPath();

    /// <summary>
    /// Returns <see langword="true"/> when a logo file exists on disk.
    /// </summary>
    bool LogoExists();
}
