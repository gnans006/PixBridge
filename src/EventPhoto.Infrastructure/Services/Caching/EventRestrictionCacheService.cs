using EventPhoto.Application.Common.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace EventPhoto.Infrastructure.Services.Caching;

/// <summary>
/// <see cref="IMemoryCache"/>-backed implementation of <see cref="IEventRestrictionCacheService"/>.
/// Registered as a singleton; entries use a 5-minute sliding expiration.
/// </summary>
public sealed class EventRestrictionCacheService(IMemoryCache cache) : IEventRestrictionCacheService
{
    private static readonly TimeSpan SlidingExpiration = TimeSpan.FromMinutes(5);

    private static string BuildKey(Guid eventId) => $"event:restrict:{eventId}";

    /// <inheritdoc />
    public bool? Get(Guid eventId)
        => cache.TryGetValue(BuildKey(eventId), out bool value) ? value : null;

    /// <inheritdoc />
    public void Set(Guid eventId, bool isRestricted)
        => cache.Set(BuildKey(eventId), isRestricted, new MemoryCacheEntryOptions
        {
            SlidingExpiration = SlidingExpiration
        });

    /// <inheritdoc />
    public void Invalidate(Guid eventId)
        => cache.Remove(BuildKey(eventId));
}
