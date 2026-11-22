using EventPhoto.Application.Common.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace EventPhoto.Infrastructure.Services.Caching;

/// <summary>
/// <see cref="IMemoryCache"/>-backed implementation of <see cref="IUserTokenVersionCacheService"/>.
/// Registered as a singleton; entries use a 60-second sliding expiration — short enough that
/// revocation (logout, password change, deactivation, role change) is felt almost immediately,
/// while still avoiding a database lookup on every single authenticated request.
/// </summary>
public sealed class UserTokenVersionCacheService(IMemoryCache cache) : IUserTokenVersionCacheService
{
    private static readonly TimeSpan SlidingExpiration = TimeSpan.FromSeconds(60);

    private static string BuildKey(Guid userId) => $"user:tv:{userId}";

    /// <inheritdoc />
    public int? Get(Guid userId)
        => cache.TryGetValue(BuildKey(userId), out int value) ? value : null;

    /// <inheritdoc />
    public void Set(Guid userId, int tokenVersion)
        => cache.Set(BuildKey(userId), tokenVersion, new MemoryCacheEntryOptions
        {
            SlidingExpiration = SlidingExpiration
        });

    /// <inheritdoc />
    public void Invalidate(Guid userId)
        => cache.Remove(BuildKey(userId));
}
