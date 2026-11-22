using EventPhoto.Domain.Entities;

namespace EventPhoto.Application.Common.Interfaces;

/// <summary>Contract for generating and validating JWT tokens.</summary>
public interface IJwtTokenService
{
    /// <summary>Generates a signed JWT access token for the given user.</summary>
    string GenerateToken(User user);

    /// <summary>Validates a token and returns the user ID if valid.</summary>
    Guid? ValidateToken(string token);

    /// <summary>
    /// Gets the configured token lifetime in hours (<c>Jwt:ExpiryHours</c>).
    /// Single source of truth for computing a token's actual <c>expiresAt</c> —
    /// callers must not hardcode or duplicate this value.
    /// </summary>
    int ExpiryHours { get; }
}
