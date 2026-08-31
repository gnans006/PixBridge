using EventPhoto.Application.Common.Interfaces;

namespace EventPhoto.Worker.Services;

/// <summary>
/// No-op implementation of <see cref="ICurrentUserService"/> for Worker background jobs.
/// Background services have no authenticated principal — all properties return <c>null</c> or <c>false</c>.
/// </summary>
public sealed class NullCurrentUserService : ICurrentUserService
{
    /// <inheritdoc />
    public Guid? UserId => null;

    /// <inheritdoc />
    public string? Username => null;

    /// <inheritdoc />
    public string? Role => null;

    /// <inheritdoc />
    public bool IsAuthenticated => false;
}
