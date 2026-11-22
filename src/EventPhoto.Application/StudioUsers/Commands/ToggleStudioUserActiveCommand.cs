using EventPhoto.Application.Common.Interfaces;
using EventPhoto.Domain.Common;
using EventPhoto.Domain.Entities;
using EventPhoto.Domain.Enums;
using EventPhoto.Domain.Interfaces;
using MediatR;

namespace EventPhoto.Application.StudioUsers.Commands;

/// <summary>Deactivates a studio user account.</summary>
public sealed record DeactivateStudioUserCommand(Guid UserId) : IRequest<Result>;

public sealed class DeactivateStudioUserCommandHandler(
    IUserRepository userRepository,
    IUserTokenVersionCacheService tokenVersionCache,
    IAuditService auditService,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeactivateStudioUserCommand, Result>
{
    public async Task<Result> Handle(DeactivateStudioUserCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(request.UserId, cancellationToken);
        if (user is null) return Result.Failure("User not found.");

        if (user.Role.IsOwner())
        {
            var ownerCount = await userRepository.CountOwnerAccountsAsync(cancellationToken);
            if (ownerCount <= 1)
                return Result.Failure("Cannot deactivate: at least one active StudioOwner must remain.");
        }

        user.Deactivate();

        // A deactivated account must not be usable with its already-issued token either.
        var previousVersion = user.TokenVersion;
        user.BumpTokenVersion();
        await userRepository.UpdateAsync(user, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        tokenVersionCache.Invalidate(user.Id);

        await auditService.LogAsync(
            action: AuditAction.Deactivated,
            entityType: "User",
            description: $"User deactivated. TokenVersion: {previousVersion}→{user.TokenVersion}.",
            userId: user.Id,
            actorName: user.DisplayName,
            entityId: user.Id.ToString(),
            cancellationToken: cancellationToken);

        return Result.Success();
    }
}

/// <summary>Activates a previously deactivated studio user account.</summary>
public sealed record ActivateStudioUserCommand(Guid UserId) : IRequest<Result>;

public sealed class ActivateStudioUserCommandHandler(
    IUserRepository userRepository,
    IUserTokenVersionCacheService tokenVersionCache,
    IAuditService auditService,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ActivateStudioUserCommand, Result>
{
    public async Task<Result> Handle(ActivateStudioUserCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(request.UserId, cancellationToken);
        if (user is null) return Result.Failure("User not found.");

        user.Activate();

        // Reactivation also bumps the version — any token issued before the account was
        // disabled should not silently resume working without a fresh login.
        var previousVersion = user.TokenVersion;
        user.BumpTokenVersion();
        await userRepository.UpdateAsync(user, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        tokenVersionCache.Invalidate(user.Id);

        await auditService.LogAsync(
            action: AuditAction.Activated,
            entityType: "User",
            description: $"User reactivated. TokenVersion: {previousVersion}→{user.TokenVersion}.",
            userId: user.Id,
            actorName: user.DisplayName,
            entityId: user.Id.ToString(),
            cancellationToken: cancellationToken);

        return Result.Success();
    }
}
