using System.Security.Cryptography;
using System.Text;
using EventPhoto.Application.Common.Interfaces;

namespace EventPhoto.Infrastructure.Services.Auth;

/// <summary>
/// Generates 256-bit cryptographically secure password reset tokens and their SHA-256 hashes.
/// </summary>
public sealed class PasswordResetTokenService : IPasswordResetTokenService
{
    /// <inheritdoc />
    public string GenerateToken()
    {
        Span<byte> bytes = stackalloc byte[32]; // 256 bits
        RandomNumberGenerator.Fill(bytes);
        return Base64UrlEncode(bytes);
    }

    /// <inheritdoc />
    public string HashToken(string rawToken)
    {
        var bytes = Encoding.UTF8.GetBytes(rawToken);
        var hash = SHA256.HashData(bytes);
        return Convert.ToHexString(hash).ToLowerInvariant();
    }

    private static string Base64UrlEncode(ReadOnlySpan<byte> bytes)
        => Convert.ToBase64String(bytes)
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');
}
