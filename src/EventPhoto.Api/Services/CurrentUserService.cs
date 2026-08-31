using EventPhoto.Application.Common.Interfaces;
using System.Security.Claims;

namespace EventPhoto.Api.Services;

/// <summary>
/// HTTP context-backed implementation of <see cref="ICurrentUserService"/>.
/// Returns <c>null</c> for all properties when there is no active HTTP context
/// (e.g. Worker background job scopes).
/// </summary>
public sealed class CurrentUserService(IHttpContextAccessor accessor) : ICurrentUserService
{
    /// <inheritdoc />
    public Guid? UserId
    {
        get
        {
            var claim = accessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(claim, out var id) ? id : null;
        }
    }

    /// <inheritdoc />
    public string? Username =>
        accessor.HttpContext?.User.FindFirstValue(ClaimTypes.Name);

    /// <inheritdoc />
    public string? Role =>
        accessor.HttpContext?.User.FindFirstValue(ClaimTypes.Role);

    /// <inheritdoc />
    public bool IsAuthenticated =>
        accessor.HttpContext?.User.Identity?.IsAuthenticated ?? false;
}
