namespace EventPhoto.Application.Common.Interfaces;

/// <summary>
/// Exposes identity information for the currently executing principal.
/// Returns <c>null</c> for all properties when there is no HTTP context (e.g. Worker background jobs).
/// </summary>
public interface ICurrentUserService
{
    /// <summary>Gets the authenticated user's identifier, or <c>null</c> when unauthenticated or in Worker context.</summary>
    Guid? UserId { get; }

    /// <summary>Gets the authenticated user's username, or <c>null</c> when unauthenticated.</summary>
    string? Username { get; }

    /// <summary>Gets the authenticated user's role claim, or <c>null</c> when unauthenticated.</summary>
    string? Role { get; }

    /// <summary>Gets a value indicating whether the current principal is authenticated.</summary>
    bool IsAuthenticated { get; }
}
