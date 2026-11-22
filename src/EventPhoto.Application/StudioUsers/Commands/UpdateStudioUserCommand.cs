using EventPhoto.Application.Common.Interfaces;
using EventPhoto.Contracts.Responses.Users;
using EventPhoto.Domain.Common;
using EventPhoto.Domain.Entities;
using EventPhoto.Domain.Enums;
using EventPhoto.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace EventPhoto.Application.StudioUsers.Commands;

/// <summary>Updates an existing studio user's profile and role.</summary>
public sealed record UpdateStudioUserCommand(
    Guid UserId,
    string FullName,
    string Email,
    string? Phone,
    string Role) : IRequest<Result<StudioUserResponse>>;

public sealed class UpdateStudioUserCommandValidator : AbstractValidator<UpdateStudioUserCommand>
{
    public UpdateStudioUserCommandValidator()
    {
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(255);
        RuleFor(x => x.Phone).MaximumLength(30).When(x => x.Phone is not null);
        RuleFor(x => x.Role).NotEmpty()
            .Must(r => Enum.TryParse<UserRole>(r, true, out _))
            .WithMessage("Role must be one of: StudioOwner, StudioManager, Operator.");
    }
}

public sealed class UpdateStudioUserCommandHandler(
    IUserRepository userRepository,
    IUserTokenVersionCacheService tokenVersionCache,
    IAuditService auditService,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateStudioUserCommand, Result<StudioUserResponse>>
{
    public async Task<Result<StudioUserResponse>> Handle(
        UpdateStudioUserCommand request,
        CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(request.UserId, cancellationToken);
        if (user is null)
            return Result.Failure<StudioUserResponse>("User not found.");

        if (await userRepository.ExistsByEmailAsync(request.Email.ToLowerInvariant(), request.UserId, cancellationToken))
            return Result.Failure<StudioUserResponse>($"Email '{request.Email}' is already registered to another account.");

        if (!Enum.TryParse<UserRole>(request.Role, true, out var role))
            return Result.Failure<StudioUserResponse>("Invalid role.");

        // Prevent demoting the last owner
        if (user.Role.IsOwner() && !role.IsOwner())
        {
            var ownerCount = await userRepository.CountOwnerAccountsAsync(cancellationToken);
            if (ownerCount <= 1)
                return Result.Failure<StudioUserResponse>("Cannot change role: at least one StudioOwner must remain.");
        }

        var previousRole = user.Role;
        user.Update(request.FullName, request.Email, request.Phone);
        user.UpdateRole(role);

        // A role change alters authorization-policy outcomes for existing tokens; bump only
        // when the role actually changed so unrelated profile edits don't force a re-login.
        var roleChanged = previousRole != role;
        var previousVersion = user.TokenVersion;
        if (roleChanged)
        {
            user.BumpTokenVersion();
        }

        await userRepository.UpdateAsync(user, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        if (roleChanged)
        {
            tokenVersionCache.Invalidate(user.Id);

            await auditService.LogAsync(
                action: AuditAction.RoleChanged,
                entityType: "User",
                description: $"Role changed from {previousRole} to {role}. TokenVersion: {previousVersion}→{user.TokenVersion}.",
                userId: user.Id,
                actorName: user.DisplayName,
                entityId: user.Id.ToString(),
                cancellationToken: cancellationToken);
        }

        return Result.Success(new StudioUserResponse(
            user.Id, user.DisplayName, user.Username, user.Email, user.Phone,
            user.Role.ToClaimValue(), user.IsActive, user.LastLoginAt, user.CreatedAt, user.UpdatedAt));
    }
}
