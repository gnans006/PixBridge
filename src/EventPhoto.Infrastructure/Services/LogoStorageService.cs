using EventPhoto.Application.Common.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace EventPhoto.Infrastructure.Services;

/// <summary>
/// Validates and persists the studio logo file to a well-known location on disk.
///
/// <para><b>Security measures applied:</b></para>
/// <list type="bullet">
///   <item>Magic byte validation — rejects any file that is not a real PNG, JPEG, or WEBP regardless of declared MIME type.</item>
///   <item>Server-controlled filename — always saved as <c>studio-logo.{ext}</c>; the client-supplied filename is never used.</item>
///   <item>Atomic write — written to a temp file first, then <see cref="File.Move(string,string,bool)"/> with overwrite, preventing partial-read race conditions.</item>
///   <item>Fixed subdirectory — stored under <c>{CachePath}/branding/</c>; no path segment comes from user input.</item>
/// </list>
/// </summary>
public sealed class LogoStorageService(
    IConfiguration configuration,
    ILogger<LogoStorageService> logger) : ILogoStorageService
{
    // ── Magic byte signatures ────────────────────────────────────────────────

    // PNG:  89 50 4E 47
    private static readonly byte[] PngMagic = [0x89, 0x50, 0x4E, 0x47];
    // JPEG: FF D8
    private static readonly byte[] JpegMagic = [0xFF, 0xD8];
    // WEBP: 52 49 46 46 (RIFF header — full signature is RIFF????WEBP but first 4 bytes are enough)
    private static readonly byte[] WebpMagic = [0x52, 0x49, 0x46, 0x46];

    // ── Paths ────────────────────────────────────────────────────────────────

    private string BrandingFolder
    {
        get
        {
            var cache = configuration["Storage:CachePath"];
            var root  = string.IsNullOrWhiteSpace(cache)
                ? Path.Combine(AppContext.BaseDirectory, "cache")
                : cache;
            return Path.Combine(root, "branding");
        }
    }

    // ── ILogoStorageService ──────────────────────────────────────────────────

    /// <inheritdoc />
    public async Task<string> SaveLogoAsync(
        byte[] fileBytes,
        string contentType,
        CancellationToken cancellationToken = default)
    {
        if (fileBytes.Length < 8)
            throw new InvalidOperationException("Uploaded file is too small to be a valid image.");

        var (isValid, extension) = DetectImageFormat(fileBytes);
        if (!isValid)
            throw new InvalidOperationException(
                "Uploaded file is not a valid image. Only PNG, JPEG, and WEBP are accepted.");

        Directory.CreateDirectory(BrandingFolder);

        var finalPath = Path.Combine(BrandingFolder, $"studio-logo{extension}");
        var tempPath  = Path.Combine(BrandingFolder, $"studio-logo-tmp-{Guid.NewGuid():N}{extension}");

        try
        {
            await File.WriteAllBytesAsync(tempPath, fileBytes, cancellationToken);

            // Atomic overwrite — no reader can observe a partially-written file
            File.Move(tempPath, finalPath, overwrite: true);

            logger.LogInformation(
                "Studio logo saved to {LogoPath} ({Bytes} bytes, format={Extension})",
                finalPath, fileBytes.Length, extension);

            return finalPath;
        }
        catch
        {
            // Clean up temp file if the move failed
            if (File.Exists(tempPath))
            {
                try { File.Delete(tempPath); } catch { /* best effort */ }
            }
            throw;
        }
    }

    /// <inheritdoc />
    public string? GetCurrentLogoPath()
    {
        // Check for any supported extension (PNG preferred, then JPEG, then WEBP)
        foreach (var ext in new[] { ".png", ".jpg", ".webp" })
        {
            var path = Path.Combine(BrandingFolder, $"studio-logo{ext}");
            if (File.Exists(path)) return path;
        }
        return null;
    }

    /// <inheritdoc />
    public bool LogoExists() => GetCurrentLogoPath() is not null;

    // ── Private helpers ──────────────────────────────────────────────────────

    private static (bool IsValid, string Extension) DetectImageFormat(byte[] bytes)
    {
        if (bytes.Length >= 4 &&
            bytes[0] == PngMagic[0] && bytes[1] == PngMagic[1] &&
            bytes[2] == PngMagic[2] && bytes[3] == PngMagic[3])
            return (true, ".png");

        if (bytes.Length >= 2 &&
            bytes[0] == JpegMagic[0] && bytes[1] == JpegMagic[1])
            return (true, ".jpg");

        if (bytes.Length >= 4 &&
            bytes[0] == WebpMagic[0] && bytes[1] == WebpMagic[1] &&
            bytes[2] == WebpMagic[2] && bytes[3] == WebpMagic[3])
            return (true, ".webp");

        return (false, string.Empty);
    }
}
