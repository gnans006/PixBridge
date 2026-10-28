using EventPhoto.Application.Common.Interfaces;
using EventPhoto.Application.Common.Models;
using EventPhoto.Application.Photos.Commands;
using EventPhoto.Application.Photos.Queries;
using EventPhoto.Contracts.Common;
using EventPhoto.Contracts.Responses.Photos;
using EventPhoto.Domain.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
namespace EventPhoto.Api.Controllers;

/// <summary>
/// Provides gallery browsing, thumbnail serving, downloads, and administrative photo operations.
/// Download access is enforced when <c>RestrictDownloadsToMatchedPhotos</c> is enabled on the event.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public sealed class PhotosController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IPhotoRepository _photoRepository;
    private readonly IEventRepository _eventRepository;
    private readonly IPhotoMatchRepository _photoMatchRepository;
    private readonly IPhotoNotificationService _photoNotificationService;
    private readonly IApplicationSettingsRepository _appSettingsRepository;
    private readonly IEventRestrictionCacheService _restrictionCache;

    /// <summary>Initializes a new instance of the <see cref="PhotosController"/> class.</summary>
    public PhotosController(
        IMediator mediator,
        IPhotoRepository photoRepository,
        IEventRepository eventRepository,
        IPhotoMatchRepository photoMatchRepository,
        IPhotoNotificationService photoNotificationService,
        IApplicationSettingsRepository appSettingsRepository,
        IEventRestrictionCacheService restrictionCache)
    {
        _mediator = mediator;
        _photoRepository = photoRepository;
        _eventRepository = eventRepository;
        _photoMatchRepository = photoMatchRepository;
        _photoNotificationService = photoNotificationService;
        _appSettingsRepository = appSettingsRepository;
        _restrictionCache = restrictionCache;
    }

    /// <summary>Returns a paged list of photos for an event.</summary>
    [HttpGet("event/{eventId:guid}")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<PhotoResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByEvent(
        Guid eventId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken cancellationToken = default)
    {
        pageSize = Math.Clamp(pageSize, 1, 200);
        var result = await _mediator.Send(new GetPhotosByEventQuery(eventId, page, pageSize), cancellationToken);
        return result.IsSuccess
            ? Ok(ApiResponse<PagedResult<PhotoResponse>>.Ok(result.Value))
            : NotFound(ApiResponse.Fail(result.Error));
    }

    /// <summary>Returns metadata for a single photo.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<PhotoResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetPhotoByIdQuery(id), cancellationToken);
        return result.IsSuccess
            ? Ok(ApiResponse<PhotoResponse>.Ok(result.Value))
            : NotFound(ApiResponse.Fail(result.Error));
    }

    /// <summary>Returns the thumbnail image for a photo.</summary>
    [HttpGet("{id:guid}/thumbnail")]
    [ProducesResponseType(typeof(FileResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetThumbnail(
        Guid id,
        [FromQuery] string? sessionToken,
        CancellationToken cancellationToken)
    {
        var photo = await _photoRepository.GetByIdAsync(id, cancellationToken);
        if (photo is null)
            return NotFound(ApiResponse.Fail($"Photo '{id}' was not found."));

        var restriction = await EnforceDownloadRestrictionAsync(id, photo.EventId, sessionToken, "view", cancellationToken);
        if (restriction is not null) return restriction;

        if (!System.IO.File.Exists(photo.ThumbnailPath))
            return NotFound(ApiResponse.Fail("Thumbnail not yet available."));

        if (!await IsPathWithinStorageRootAsync(photo.ThumbnailPath, cancellationToken))
            return StatusCode(StatusCodes.Status403Forbidden, ApiResponse.Fail("File access denied."));

        var stream = new System.IO.FileStream(photo.ThumbnailPath, System.IO.FileMode.Open, System.IO.FileAccess.Read, System.IO.FileShare.Read, 65536, useAsync: true);
        return File(stream, photo.MimeType ?? "image/jpeg");
    }

    /// <summary>Views the full-resolution photo without recording a download.</summary>
    [HttpGet("{id:guid}/view")]
    [ProducesResponseType(typeof(FileResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ViewPhoto(
        Guid id,
        [FromQuery] string? sessionToken,
        CancellationToken cancellationToken)
    {
        var photo = await _photoRepository.GetByIdAsync(id, cancellationToken);
        if (photo is null)
            return NotFound(ApiResponse.Fail($"Photo '{id}' was not found."));

        var restriction = await EnforceDownloadRestrictionAsync(id, photo.EventId, sessionToken, "view", cancellationToken);
        if (restriction is not null) return restriction;

        if (!System.IO.File.Exists(photo.OriginalPath))
            return NotFound(ApiResponse.Fail("Photo file not found on disk."));

        if (!await IsPathWithinStorageRootAsync(photo.OriginalPath, cancellationToken))
            return StatusCode(StatusCodes.Status403Forbidden, ApiResponse.Fail("File access denied."));

        var stream = new FileStream(photo.OriginalPath, FileMode.Open, FileAccess.Read, FileShare.Read, 65536, useAsync: true);
        return File(stream, photo.MimeType ?? "image/jpeg");
    }

    /// <summary>
    /// Downloads the full-resolution photo.
    /// When <c>RestrictDownloadsToMatchedPhotos=true</c>, a valid <c>sessionToken</c>
    /// query parameter is required and the photo must appear in the session's matched results.
    /// </summary>
    [HttpGet("{id:guid}/download")]
    [EnableRateLimiting("downloads")]
    [ProducesResponseType(typeof(FileResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Download(
        Guid id,
        [FromQuery] string? sessionToken,
        CancellationToken cancellationToken)
    {
        var photo = await _photoRepository.GetByIdAsync(id, cancellationToken);
        if (photo is null)
            return NotFound(ApiResponse.Fail($"Photo '{id}' was not found."));

        var restriction = await EnforceDownloadRestrictionAsync(id, photo.EventId, sessionToken, "download", cancellationToken);
        if (restriction is not null) return restriction;

        var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
        var userAgent = Request.Headers.UserAgent.ToString();

        var result = await _mediator.Send(
            new DownloadPhotoQuery(id, ipAddress, userAgent, sessionToken),
            cancellationToken);

        if (result.IsFailure)
            return NotFound(ApiResponse.Fail(result.Error));

        var download = result.Value;
        if (download.FilePath is not null)
        {
            if (!await IsPathWithinStorageRootAsync(download.FilePath, cancellationToken))
                return StatusCode(StatusCodes.Status403Forbidden, ApiResponse.Fail("File access denied."));
            return PhysicalFile(download.FilePath, download.MimeType, download.FileName);
        }

        return File(download.Data!, download.MimeType, download.FileName);
    }

    // ── Private helpers ───────────────────────────────────────────────────────

    /// <summary>
    /// Enforces <c>RestrictDownloadsToMatchedPhotos</c> for thumbnail, view, and download endpoints.
    /// Returns a 403 <see cref="IActionResult"/> when access is denied; returns <c>null</c> when access is allowed.
    /// Unrestricted events always return <c>null</c> immediately.
    /// </summary>
    /// <remarks>
    /// Performance: the event's restriction flag is cached for 5 minutes per event via
    /// <see cref="IEventRestrictionCacheService"/> (invalidated on gallery-settings updates)
    /// to avoid loading the full event row on every photo request. When the event is
    /// restricted, session validation and match authorisation are combined into a single query.
    /// </remarks>
    private async Task<IActionResult?> EnforceDownloadRestrictionAsync(
        Guid photoId,
        Guid eventId,
        string? sessionToken,
        string context,
        CancellationToken cancellationToken)
    {
        var isRestricted = _restrictionCache.Get(eventId);
        if (isRestricted is null)
        {
            var eventEntity = await _eventRepository.GetByIdAsync(eventId, cancellationToken);
            if (eventEntity is null)
                return null;

            isRestricted = eventEntity.RestrictDownloadsToMatchedPhotos;
            _restrictionCache.Set(eventId, isRestricted.Value);
        }

        if (!isRestricted.Value)
            return null;

        if (string.IsNullOrWhiteSpace(sessionToken))
            return StatusCode(StatusCodes.Status403Forbidden,
                ApiResponse.Fail($"A session token is required to {context} photos for this event."));

        var isAccessible = await _photoMatchRepository.IsPhotoAccessibleByTokenAsync(sessionToken, photoId, cancellationToken);
        if (!isAccessible)
            return StatusCode(StatusCodes.Status403Forbidden,
                ApiResponse.Fail("Session not found, expired, or you don't have access to this photo."));

        return null;
    }

    /// <summary>Deletes a photo and its associated files.</summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Policy = "ManagerOrOwner")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var existingPhoto = await _photoRepository.GetByIdAsync(id, cancellationToken);
        if (existingPhoto is null)
            return NotFound(ApiResponse.Fail($"Photo '{id}' was not found."));

        var result = await _mediator.Send(new DeletePhotoCommand(id), cancellationToken);
        if (result.IsFailure)
            return NotFound(ApiResponse.Fail(result.Error));

        await _photoNotificationService.NotifyPhotoDeletedAsync(existingPhoto.EventId, existingPhoto.Id, cancellationToken);
        return Ok(ApiResponse.Ok());
    }

    // ── Security helpers ──────────────────────────────────────────────────────

    /// <summary>
    /// Validates that <paramref name="filePath"/> is within an allowed storage root.
    /// Returns <see langword="false"/> when the path resolves outside of the configured
    /// photo/cache storage directories — prevents serving arbitrary files from disk.
    /// </summary>
    private async Task<bool> IsPathWithinStorageRootAsync(string filePath, CancellationToken cancellationToken)
    {
        try
        {
            var canonical = Path.GetFullPath(filePath);

            // AppContext.BaseDirectory covers thumbnails and watermark cache stored
            // alongside the binary (legacy default before custom path is configured).
            var appBase = Path.GetFullPath(AppContext.BaseDirectory);
            if (canonical.StartsWith(appBase, StringComparison.OrdinalIgnoreCase))
                return true;

            // Configured photo storage path (set during setup wizard).
            var settings = await _appSettingsRepository.GetAsync(cancellationToken);
            if (settings?.PhotoStoragePath is { Length: > 0 } photoRoot)
            {
                var canonicalRoot = Path.GetFullPath(photoRoot);
                if (canonical.StartsWith(canonicalRoot, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            if (settings?.CacheStoragePath is { Length: > 0 } cacheRoot)
            {
                var canonicalCache = Path.GetFullPath(cacheRoot);
                if (canonical.StartsWith(canonicalCache, StringComparison.OrdinalIgnoreCase))
                    return true;
            }

            return false;
        }
        catch
        {
            // Invalid path format — treat as disallowed
            return false;
        }
    }
}
