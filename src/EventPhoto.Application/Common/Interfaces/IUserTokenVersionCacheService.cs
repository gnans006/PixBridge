namespace EventPhoto.Application.Common.Interfaces;

/// <summary>
/// Caches each user's current <c>TokenVersion</c> so the JWT authentication pipeline
/// (<c>OnTokenValidated</c>) doesn't need a database round-trip on every authenticated
/// request to check for revocation.
///
/// <para>
/// Entries expire on a short sliding window as a safety net; command handlers that bump
/// a user's token version (password change, deactivation, role change, logout, etc.)
/// call <see cref="Invalidate"/> so the next request re-reads the authoritative value.
/// </para>
/// </summary>
public interface IUserTokenVersionCacheService
{
    /// <summary>
    /// Returns the cached token version for <paramref name="userId"/>, or <see langword="null"/>
    /// on a cache miss (caller should load the user and call <see cref="Set"/>).
    /// </summary>
    int? Get(Guid userId);

    /// <summary>Stores the current token version for <paramref name="userId"/>.</summary>
    void Set(Guid userId, int tokenVersion);

    /// <summary>Removes any cached entry for <paramref name="userId"/>. Call after bumping the version.</summary>
    void Invalidate(Guid userId);
}
