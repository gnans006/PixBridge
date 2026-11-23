using EventPhoto.Domain.Entities;

namespace EventPhoto.Domain.Interfaces;

/// <summary>
/// Repository contract for <see cref="PasswordResetToken"/> entities.
/// </summary>
public interface IPasswordResetTokenRepository
{
    /// <summary>Adds a new password reset token.</summary>
    Task AddAsync(PasswordResetToken token, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a token by its SHA-256 hash. Used on the reset-password path — the raw token
    /// from the client is hashed first, then looked up by this unique value.
    /// </summary>
    Task<PasswordResetToken?> GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns every currently active (unused, unrevoked, unexpired) token for the given user.
    /// Used to enforce the single-active-token invariant before issuing a new one.
    /// </summary>
    Task<List<PasswordResetToken>> GetActiveTokensForUserAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Marks the given token as modified so changes are persisted on the next save.</summary>
    Task UpdateAsync(PasswordResetToken token, CancellationToken cancellationToken = default);
}
