using EventPhoto.Domain.Common;
using EventPhoto.Domain.Exceptions;

namespace EventPhoto.Domain.Entities;

/// <summary>
/// Well-known reasons a <see cref="PasswordResetToken"/> was revoked before natural expiry.
/// </summary>
public static class PasswordResetTokenRevocationReason
{
    /// <summary>A newer token was issued for the same user — only one active token may exist at a time.</summary>
    public const string NewTokenIssued = "NewTokenIssued";

    /// <summary>The user changed their password through the normal (authenticated) change-password flow.</summary>
    public const string PasswordChanged = "PasswordChanged";

    /// <summary>A different reset token for the same user was successfully consumed.</summary>
    public const string PasswordResetCompleted = "PasswordResetCompleted";

    /// <summary>An administrator force-reset the user's password.</summary>
    public const string AdminReset = "AdminReset";
}

/// <summary>
/// A single-use, time-limited credential that authorizes exactly one password reset.
/// The raw token is never persisted — only its SHA-256 hash (see <see cref="TokenHash"/>).
/// </summary>
public sealed class PasswordResetToken : Entity
{
    private PasswordResetToken()
    {
    }

    /// <summary>Gets the identifier of the user this token was issued for.</summary>
    public Guid UserId { get; private set; }

    /// <summary>Gets the SHA-256 hash (lowercase hex) of the raw token. The raw token itself is never stored.</summary>
    public string TokenHash { get; private set; } = string.Empty;

    /// <summary>Gets the UTC timestamp when this token was issued.</summary>
    public DateTimeOffset CreatedAtUtc { get; private set; }

    /// <summary>Gets the UTC timestamp after which this token is no longer valid.</summary>
    public DateTimeOffset ExpiresAtUtc { get; private set; }

    /// <summary>Gets the UTC timestamp when this token was consumed by a successful reset, or <see langword="null"/> if unused.</summary>
    public DateTimeOffset? UsedAtUtc { get; private set; }

    /// <summary>Gets the UTC timestamp when this token was revoked before use, or <see langword="null"/> if not revoked.</summary>
    public DateTimeOffset? RevokedAtUtc { get; private set; }

    /// <summary>Gets the reason this token was revoked (see <see cref="PasswordResetTokenRevocationReason"/>), or <see langword="null"/> if not revoked.</summary>
    public string? RevocationReason { get; private set; }

    /// <summary>Gets the client IP address that requested this token, if known.</summary>
    public string? RequestedFromIp { get; private set; }

    /// <summary>Gets the client User-Agent that requested this token, if known.</summary>
    public string? RequestedUserAgent { get; private set; }

    /// <summary>Gets a value indicating whether this token was created by an automated/system process rather than a direct user request.</summary>
    public bool CreatedBySystem { get; private set; }

    /// <summary>
    /// Gets a value indicating whether this token can still be consumed:
    /// not used, not revoked, and not past its expiry.
    /// </summary>
    public bool IsActive => UsedAtUtc is null && RevokedAtUtc is null && ExpiresAtUtc > DateTimeOffset.UtcNow;

    /// <summary>Creates a new password reset token record.</summary>
    /// <param name="userId">The user this token is issued for.</param>
    /// <param name="tokenHash">The SHA-256 hash of the raw token (never the raw token itself).</param>
    /// <param name="ttl">How long the token remains valid.</param>
    /// <param name="requestedFromIp">The requesting client's IP address, if known.</param>
    /// <param name="requestedUserAgent">The requesting client's User-Agent, if known.</param>
    /// <param name="createdBySystem">Whether this token was issued by an automated process (default: direct user request).</param>
    public static PasswordResetToken Create(
        Guid userId,
        string tokenHash,
        TimeSpan ttl,
        string? requestedFromIp = null,
        string? requestedUserAgent = null,
        bool createdBySystem = false)
    {
        if (userId == Guid.Empty)
        {
            throw new DomainException("UserId is required.");
        }

        if (string.IsNullOrWhiteSpace(tokenHash))
        {
            throw new DomainException("TokenHash is required.");
        }

        var now = DateTimeOffset.UtcNow;

        return new PasswordResetToken
        {
            UserId = userId,
            TokenHash = tokenHash,
            CreatedAtUtc = now,
            ExpiresAtUtc = now.Add(ttl),
            RequestedFromIp = requestedFromIp,
            RequestedUserAgent = requestedUserAgent,
            CreatedBySystem = createdBySystem,
        };
    }

    /// <summary>
    /// Marks this token as consumed. Idempotent guard: throws if the token was already
    /// used or revoked, or has expired — callers must check <see cref="IsActive"/> first,
    /// this is a defense-in-depth invariant, not the primary validation path.
    /// </summary>
    public void MarkUsed()
    {
        if (UsedAtUtc is not null)
        {
            throw new DomainException("Password reset token has already been used.");
        }

        if (RevokedAtUtc is not null)
        {
            throw new DomainException("Password reset token has been revoked.");
        }

        if (ExpiresAtUtc <= DateTimeOffset.UtcNow)
        {
            throw new DomainException("Password reset token has expired.");
        }

        UsedAtUtc = DateTimeOffset.UtcNow;
        Touch();
    }

    /// <summary>
    /// Revokes this token before it was used, recording why. No-op if the token was
    /// already used or already revoked — revocation never overwrites a used token's state.
    /// </summary>
    /// <param name="reason">One of the <see cref="PasswordResetTokenRevocationReason"/> constants.</param>
    public void Revoke(string reason)
    {
        if (UsedAtUtc is not null || RevokedAtUtc is not null)
        {
            return;
        }

        RevokedAtUtc = DateTimeOffset.UtcNow;
        RevocationReason = reason;
        Touch();
    }
}
