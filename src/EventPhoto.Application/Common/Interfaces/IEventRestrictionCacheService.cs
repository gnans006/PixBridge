namespace EventPhoto.Application.Common.Interfaces;

/// <summary>
/// Caches the per-event <c>RestrictDownloadsToMatchedPhotos</c> flag so the photo-serving
/// endpoints (thumbnail, view, download) don't need to load the full event row on every request.
///
/// <para>
/// Entries expire on a short sliding window as a safety net; command handlers that change
/// the flag call <see cref="Invalidate"/> so readers never observe stale data for longer
/// than the time it takes the write to complete.
/// </para>
/// </summary>
public interface IEventRestrictionCacheService
{
    /// <summary>
    /// Returns the cached restriction flag for <paramref name="eventId"/>, or <see langword="null"/>
    /// on a cache miss (caller should load the event and call <see cref="Set"/>).
    /// </summary>
    bool? Get(Guid eventId);

    /// <summary>Stores the restriction flag for <paramref name="eventId"/>.</summary>
    void Set(Guid eventId, bool isRestricted);

    /// <summary>Removes any cached entry for <paramref name="eventId"/>. Call after updating the flag.</summary>
    void Invalidate(Guid eventId);
}
