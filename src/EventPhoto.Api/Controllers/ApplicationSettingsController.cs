using EventPhoto.Application.ApplicationSettings.Commands;
using EventPhoto.Application.ApplicationSettings.Queries;
using EventPhoto.Application.Common.Interfaces;
using EventPhoto.Contracts.Common;
using EventPhoto.Contracts.Requests.Settings;
using EventPhoto.Contracts.Responses.Settings;
using EventPhoto.Domain.Enums;
using EventPhoto.Domain.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventPhoto.Api.Controllers;

/// <summary>
/// Manages application-wide settings: studio identity, public URL, network info, and defaults.
/// Route: <c>/api/settings/application</c>
/// </summary>
[ApiController]
[Route("api/settings")]
[Authorize(Policy = "OwnerOnly")]
[Produces("application/json")]
public sealed class ApplicationSettingsController(
    IMediator mediator,
    ILogoStorageService logoStorageService,
    IApplicationSettingsRepository applicationSettingsRepository,
    ISubscriptionRepository subscriptionRepository,
    IUnitOfWork unitOfWork) : ControllerBase
{
    // ── GET /api/settings/application ────────────────────────────────────────

    /// <summary>Returns the current application settings.</summary>
    [HttpGet("application")]
    [ProducesResponseType(typeof(ApiResponse<ApplicationSettingsResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetApplicationSettingsQuery(), cancellationToken);
        var dto = result.Value!;
        var response = new ApplicationSettingsResponse(
            dto.Id,
            dto.StudioName,
            dto.ServerName,
            dto.PublicBaseUrl,
            dto.ServerPort,
            dto.DefaultEventGalleryMode.ToString(),
            dto.EnableWatermarkByDefault,
            dto.EnableFaceRecognitionByDefault,
            dto.Phone,
            dto.Email,
            dto.Website,
            dto.Address,
            dto.Instagram,
            dto.Facebook,
            dto.WhatsApp,
            dto.LogoPath,
            dto.GstNumber,
            dto.PrimaryColor,
            dto.SecondaryColor,
            dto.BrandTheme,
            dto.GalleryTheme,
            dto.QrTheme,
            dto.DefaultWatermarkProfileId,
            dto.CreatedAt,
            dto.UpdatedAt,
            dto.IsSetupComplete,
            dto.IsPasswordChanged,
            dto.PhotoStoragePath,
            dto.CacheStoragePath,
            dto.SetupCompletedAt);

        return Ok(ApiResponse<ApplicationSettingsResponse>.Ok(response));
    }

    // ── PUT /api/settings/application ────────────────────────────────────────

    /// <summary>Updates the application settings.</summary>
    [HttpPut("application")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Update(
        [FromBody] UpdateApplicationSettingsRequest request,
        CancellationToken cancellationToken)
    {
        if (!Enum.TryParse<GalleryMode>(request.DefaultEventGalleryMode, ignoreCase: true, out var galleryMode))
        {
            return BadRequest(ApiResponse.Fail(
                $"Invalid gallery mode '{request.DefaultEventGalleryMode}'. Valid values: GalleryOnly, FaceSearchOnly, Hybrid."));
        }

        var command = new UpdateApplicationSettingsCommand(
            request.StudioName,
            request.ServerName,
            request.PublicBaseUrl,
            request.ServerPort,
            galleryMode,
            request.EnableWatermarkByDefault,
            request.EnableFaceRecognitionByDefault);

        var result = await mediator.Send(command, cancellationToken);
        return result.IsSuccess
            ? Ok(ApiResponse.Ok())
            : BadRequest(ApiResponse.Fail(result.Error!));
    }
    // ── PUT /api/settings/studio-profile ─────────────────────────────────────────

    /// <summary>Updates studio profile fields (contact info, social links, logo).</summary>
    [HttpPut("studio-profile")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateStudioProfile(
        [FromBody] UpdateStudioProfileRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateStudioProfileCommand(
            request.Phone,
            request.Email,
            request.Website,
            request.Address,
            request.Instagram,
            request.Facebook,
            request.WhatsApp,
            request.LogoPath,
            request.GstNumber);

        var result = await mediator.Send(command, cancellationToken);
        return result.IsSuccess
            ? Ok(ApiResponse.Ok())
            : BadRequest(ApiResponse.Fail(result.Error!));
    }

    // ── PUT /api/settings/branding ───────────────────────────────────────────────

    /// <summary>Updates branding colors and theme.</summary>
    [HttpPut("branding")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateBranding(
        [FromBody] UpdateBrandingRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateBrandingCommand(
            request.PrimaryColor,
            request.SecondaryColor,
            request.BrandTheme,
            request.GalleryTheme,
            request.QrTheme,
            request.DefaultWatermarkProfileId);

        var result = await mediator.Send(command, cancellationToken);
        return result.IsSuccess
            ? Ok(ApiResponse.Ok())
            : BadRequest(ApiResponse.Fail(result.Error!));
    }
    // ── POST /api/settings/logo ───────────────────────────────────────────────

    /// <summary>
    /// Uploads the studio logo. Accepts PNG, JPEG, or WEBP up to 2 MB.
    /// Magic bytes are validated server-side — Content-Type header alone is not trusted.
    /// The logo is saved atomically and the studio profile <c>LogoPath</c> is updated.
    /// </summary>
    [HttpPost("logo")]
    [RequestSizeLimit(2 * 1024 * 1024)]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(ApiResponse<LogoUploadResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UploadLogo(
        IFormFile file,
        CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
            return BadRequest(ApiResponse.Fail("No file provided."));

        if (file.Length > 2 * 1024 * 1024)
            return BadRequest(ApiResponse.Fail("Logo file must not exceed 2 MB."));

        byte[] bytes;
        using (var ms = new MemoryStream())
        {
            await file.CopyToAsync(ms, cancellationToken);
            bytes = ms.ToArray();
        }

        string savedPath;
        try
        {
            savedPath = await logoStorageService.SaveLogoAsync(bytes, file.ContentType, cancellationToken);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse.Fail(ex.Message));
        }

        // Update ApplicationSettings.LogoPath so watermark pipeline can read it
        var settings = await applicationSettingsRepository.GetOrCreateDefaultAsync(cancellationToken);
        settings.UpdateStudioProfile(
            settings.Phone, settings.Email, settings.Website, settings.Address,
            settings.Instagram, settings.Facebook, settings.WhatsApp,
            savedPath, settings.GstNumber);
        await applicationSettingsRepository.UpdateAsync(settings, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Ok(ApiResponse<LogoUploadResponse>.Ok(new LogoUploadResponse(
            savedPath,
            Url.Action(nameof(GetLogoPreview), "ApplicationSettings")!)));
    }

    // ── GET /api/settings/logo/preview ───────────────────────────────────────

    /// <summary>
    /// Streams the current studio logo as an image so the browser can display it.
    /// Returns 404 when no logo has been uploaded.
    /// </summary>
    [HttpGet("logo/preview")]
    [ProducesResponseType(typeof(FileResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public IActionResult GetLogoPreview()
    {
        var path = logoStorageService.GetCurrentLogoPath();
        if (path is null || !System.IO.File.Exists(path))
            return NotFound(ApiResponse.Fail("No studio logo has been uploaded yet."));

        var ext = Path.GetExtension(path).ToLowerInvariant();
        var mime = ext switch
        {
            ".png"  => "image/png",
            ".webp" => "image/webp",
            _       => "image/jpeg",
        };

        var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 65536, useAsync: true);
        Response.Headers["Cache-Control"] = "public, max-age=3600";
        return File(stream, mime);
    }

    // ── GET /api/settings/network-info ───────────────────────────────────────

    /// <summary>Returns real-time LAN network information for the current server.</summary>
    [HttpGet("network-info")]
    [ProducesResponseType(typeof(ApiResponse<NetworkInformationResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetNetworkInfo(
        [FromQuery] int port = 5000,
        CancellationToken cancellationToken = default)
    {
        var result = await mediator.Send(new GetCurrentNetworkInformationQuery(port), cancellationToken);
        var dto = result.Value!;
        var response = new NetworkInformationResponse(
            dto.HostName,
            dto.MachineName,
            dto.PrimaryIpAddress,
            dto.Port,
            dto.AllIpAddresses,
            dto.AccessibleLanUrl,
            dto.IsLanReachable);

        return Ok(ApiResponse<NetworkInformationResponse>.Ok(response));
    }

    // ── GET /api/settings/test-public-url ───────────────────────────────────────────────────

    /// <summary>Tests whether a URL is reachable from the server.</summary>
    [HttpPost("test-public-url")]
    [ProducesResponseType(typeof(ApiResponse<TestPublicUrlResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> TestPublicUrl(
        [FromBody] TestPublicUrlRequest request,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ValidatePublicBaseUrlCommand(request.Url), cancellationToken);
        var v = result.Value!;
        var response = new TestPublicUrlResponse(v.IsReachable, v.StatusCode, v.ResponseTimeMs, v.ErrorMessage);
        return Ok(ApiResponse<TestPublicUrlResponse>.Ok(response));
    }

    // ── GET /api/settings/setup-status ───────────────────────────────────────

    /// <summary>
    /// Returns a lightweight setup-completion summary used by the first-run wizard
    /// and the Dashboard setup-health banner.
    /// This endpoint is intentionally accessible to any authenticated role so that
    /// Managers and Operators also see the banner when setup is incomplete.
    /// </summary>
    [HttpGet("setup-status")]
    [Authorize(Policy = "OperatorOrAbove")]
    [ProducesResponseType(typeof(ApiResponse<SetupStatusResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSetupStatus(CancellationToken cancellationToken)
    {
        var settings = await applicationSettingsRepository.GetOrCreateDefaultAsync(cancellationToken);
        var subscription = await subscriptionRepository.GetAsync(cancellationToken);

        var hasStudioName  = !string.IsNullOrWhiteSpace(settings.StudioName)
                             && settings.StudioName != "My Photography Studio";
        var hasLogo        = !string.IsNullOrWhiteSpace(settings.LogoPath);
        var hasStorage     = !string.IsNullOrWhiteSpace(settings.PhotoStoragePath);
        var hasLicense     = subscription is { State: Domain.Enums.SubscriptionState.Active };

        // Required steps: password changed, studio name set, storage path set
        var completedRequired = (settings.IsPasswordChanged ? 1 : 0)
                              + (hasStudioName ? 1 : 0)
                              + (hasStorage    ? 1 : 0);

        var response = new SetupStatusResponse(
            settings.IsSetupComplete,
            settings.IsPasswordChanged,
            hasStudioName,
            hasLogo,
            hasStorage,
            hasLicense,
            completedRequired,
            TotalRequiredSteps: 3);

        return Ok(ApiResponse<SetupStatusResponse>.Ok(response));
    }

    // ── POST /api/settings/complete-setup ────────────────────────────────────

    /// <summary>
    /// Marks the first-run setup wizard as complete.
    /// Called by the wizard's final step "Finish" button.
    /// Requires studio name to be set and password to have been changed.
    /// </summary>
    [HttpPost("complete-setup")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CompleteSetup(CancellationToken cancellationToken)
    {
        var settings = await applicationSettingsRepository.GetOrCreateDefaultAsync(cancellationToken);

        try
        {
            settings.CompleteSetup();
        }
        catch (Domain.Exceptions.DomainException ex)
        {
            return BadRequest(ApiResponse.Fail(ex.Message));
        }

        await applicationSettingsRepository.UpdateAsync(settings, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Ok(ApiResponse.Ok());
    }

    // ── POST /api/settings/validate-storage-path ─────────────────────────────

    /// <summary>
    /// Validates a file-system path for use as the photo storage root.
    /// Checks existence, writability, free space, and safety (not a system folder).
    /// This is a read-only check — it does not create the directory; the directory
    /// is created only when the path is actually saved via <see cref="SaveStoragePaths"/>.
    /// </summary>
    [HttpPost("validate-storage-path")]
    [ProducesResponseType(typeof(ApiResponse<StoragePathValidationResponse>), StatusCodes.Status200OK)]
    public IActionResult ValidateStoragePath([FromBody] ValidateStoragePathRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Path))
            return Ok(ApiResponse<StoragePathValidationResponse>.Ok(
                new StoragePathValidationResponse(false, false, false, false, 0, null, "Path is required.")));

        var path = request.Path.Trim();

        // Block known OS system folders
        var systemRoots = new[]
        {
            Environment.GetFolderPath(Environment.SpecialFolder.Windows),
            Environment.GetFolderPath(Environment.SpecialFolder.System),
            Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
            Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),
        };
        if (systemRoots.Any(r => !string.IsNullOrEmpty(r) &&
            path.StartsWith(r, StringComparison.OrdinalIgnoreCase)))
        {
            return Ok(ApiResponse<StoragePathValidationResponse>.Ok(
                new StoragePathValidationResponse(false, false, false, false, 0, null,
                    "This path is a system folder and cannot be used for photo storage.")));
        }

        bool exists    = Directory.Exists(path);
        const bool wasCreated = false; // validation is read-only; directories are created only on save

        // Determine the nearest existing ancestor to probe for write access when the
        // target path itself does not exist yet (we never create it here).
        var probeDir = path;
        if (!exists)
        {
            var ancestor = Directory.GetParent(path);
            while (ancestor is not null && !ancestor.Exists)
            {
                ancestor = ancestor.Parent;
            }

            if (ancestor is null)
            {
                return Ok(ApiResponse<StoragePathValidationResponse>.Ok(
                    new StoragePathValidationResponse(false, false, false, false, 0, null,
                        "Could not resolve this path.")));
            }

            probeDir = ancestor.FullName;
        }

        // Test write access (on the target folder if it exists, otherwise its nearest
        // existing ancestor, to approximate whether creating it later would succeed).
        bool isWritable = false;
        try
        {
            var probe = Path.Combine(probeDir, $".pixbridge_write_test_{Guid.NewGuid():N}");
            System.IO.File.WriteAllText(probe, "ok");
            System.IO.File.Delete(probe);
            isWritable = true;
        }
        catch
        {
            return Ok(ApiResponse<StoragePathValidationResponse>.Ok(
                new StoragePathValidationResponse(false, exists, false, wasCreated, 0, null,
                    "PixBridge does not have write permission to this folder.")));
        }

        // Free space
        double freeGb = 0;
        string? warning = null;
        try
        {
            var drive   = new DriveInfo(Path.GetPathRoot(path)!);
            freeGb      = drive.AvailableFreeSpace / 1_073_741_824.0;

            if (freeGb < 20)
                warning = $"Only {freeGb:F1} GB free. We recommend at least 50 GB for event photo storage.";
            else if (path.StartsWith(
                         Path.GetPathRoot(Environment.GetFolderPath(Environment.SpecialFolder.Windows)) ?? "C:\\",
                         StringComparison.OrdinalIgnoreCase))
                warning = "Storing photos on the system drive (C:\\) is not recommended. Use a secondary drive for better performance.";
        }
        catch { /* free-space check is best-effort */ }

        return Ok(ApiResponse<StoragePathValidationResponse>.Ok(
            new StoragePathValidationResponse(true, exists, isWritable, wasCreated, freeGb, warning, null)));
    }

    // ── PUT /api/settings/storage-paths ──────────────────────────────────────

    /// <summary>Saves the photo and cache storage paths chosen during the setup wizard.</summary>
    [HttpPut("storage-paths")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> SaveStoragePaths(
        [FromBody] SaveStoragePathsRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.PhotoStoragePath))
            return BadRequest(ApiResponse.Fail("Photo storage path is required."));

        var settings = await applicationSettingsRepository.GetOrCreateDefaultAsync(cancellationToken);

        try
        {
            settings.UpdateStoragePaths(request.PhotoStoragePath, request.CacheStoragePath);
        }
        catch (Domain.Exceptions.DomainException ex)
        {
            return BadRequest(ApiResponse.Fail(ex.Message));
        }

        // Directories are created here — at the point the paths are actually persisted —
        // rather than as a side effect of validation.
        try
        {
            Directory.CreateDirectory(request.PhotoStoragePath);
            if (!string.IsNullOrWhiteSpace(request.CacheStoragePath))
                Directory.CreateDirectory(request.CacheStoragePath);
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse.Fail($"Could not create storage directory: {ex.Message}"));
        }

        await applicationSettingsRepository.UpdateAsync(settings, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Ok(ApiResponse.Ok());
    }
}
