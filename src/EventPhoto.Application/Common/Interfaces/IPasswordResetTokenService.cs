namespace EventPhoto.Application.Common.Interfaces;

/// <summary>
/// Generates and verifies cryptographically secure, single-use password reset tokens.
/// Raw tokens are never persisted — only <see cref="HashToken"/> output is stored.
/// </summary>
public interface IPasswordResetTokenService
{
    /// <summary>
    /// Generates a new 256-bit cryptographically secure random token, Base64Url-encoded.
    /// Uses <see cref="System.Security.Cryptography.RandomNumberGenerator"/> — never
    /// <see cref="Guid"/> or timestamp-derived values, which are not suitable as security tokens.
    /// </summary>
    string GenerateToken();

    /// <summary>
    /// Computes the SHA-256 hash (lowercase hex string) of a raw token, for storage and lookup.
    /// </summary>
    string HashToken(string rawToken);
}
