using EventPhoto.Application.Common.Interfaces;
using EventPhoto.Domain.Common;
using EventPhoto.Domain.Entities;
using EventPhoto.Domain.Interfaces;
using MediatR;

namespace EventPhoto.Application.Auth.Commands;

/// <summary>
/// Logs the current user out by bumping their <c>TokenVersion</c>, which immediately
/// invalidates every JWT issued to them — including the one used to call this endpoint.
///
/// <para>
/// Because this is a single-counter-per-user design (no session/device table), there is
/// no way to invalidate only the calling device's token: this always logs the user out
/// everywhere. Callers/UI should present this truthfully (e.g. "Log out of all devices"),
/// not as a single-device-only action.
/// </para>
/// </summary>
/// <param name="UserId">The authenticated user's identifier.</param>
public sealed record LogoutCommand(Guid UserId) : IRequest<Result>;

/// <summary>Handles <see cref="LogoutCommand"/>.</summary>
public sealed class LogoutCommandHandler(
    IUserRepository userRepository,
    IUserTokenVersionCacheService tokenVersionCache,
    IUnitOfWork unitOfWork,
    IAuditService auditService)
    : IRequestHandler<LogoutCommand, Result>
{
    /// <inheritdoc />
    public async Task<Result> Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(request.UserId, cancellationToken);
        if (user is null)
        {
            return Result.Failure("User not found.");
        }

        var previousVersion = user.TokenVersion;
        user.BumpTokenVersion();
        await userRepository.UpdateAsync(user, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        tokenVersionCache.Invalidate(user.Id);

        await auditService.LogAsync(
            action: AuditAction.Logout,
            entityType: "User",
            description: $"Logged out (all devices). TokenVersion: {previousVersion}→{user.TokenVersion}.",
            userId: user.Id,
            actorName: user.DisplayName,
            entityId: user.Id.ToString(),
            cancellationToken: cancellationToken);

        return Result.Success();
    }
}
