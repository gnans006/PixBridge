using EventPhoto.Application.Common.Interfaces;
using EventPhoto.Domain.Common;
using EventPhoto.Domain.Entities;
using EventPhoto.Domain.Interfaces;
using MediatR;

namespace EventPhoto.Application.Auth.Commands;

/// <summary>Command to change an admin user's password.</summary>
public sealed record ChangePasswordCommand(Guid UserId, string CurrentPassword, string NewPassword, string ConfirmNewPassword) : IRequest<Result>;

/// <summary>Handles the <see cref="ChangePasswordCommand"/>.</summary>
public sealed class ChangePasswordCommandHandler(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher,
    IApplicationSettingsRepository applicationSettingsRepository,
    IPasswordResetTokenRepository tokenRepository,
    IUserTokenVersionCacheService tokenVersionCache,
    IAuditService auditService,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ChangePasswordCommand, Result>
{
    /// <inheritdoc />
    public async Task<Result> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
    {
        if (request.NewPassword != request.ConfirmNewPassword)
            return Result.Failure("New password and confirmation do not match.");

        var user = await userRepository.GetByIdAsync(request.UserId, cancellationToken);
        if (user is null)
            return Result.Failure("User not found.");

        if (!passwordHasher.Verify(request.CurrentPassword, user.PasswordHash))
            return Result.Failure("Current password is incorrect.");

        user.ChangePassword(passwordHasher.Hash(request.NewPassword));

        // Invalidate every previously issued JWT — a password change must force
        // re-authentication everywhere, including the session that just performed it.
        var previousVersion = user.TokenVersion;
        user.BumpTokenVersion();
        await userRepository.UpdateAsync(user, cancellationToken);

        // A still-outstanding "forgot password" link must not remain usable once the
        // user has already changed their password through the authenticated flow.
        var activeResetTokens = await tokenRepository.GetActiveTokensForUserAsync(user.Id, cancellationToken);
        foreach (var token in activeResetTokens)
        {
            token.Revoke(PasswordResetTokenRevocationReason.PasswordChanged);
            await tokenRepository.UpdateAsync(token, cancellationToken);
        }

        // Mark password as changed in setup tracking — safe to call even after setup is complete.
        try
        {
            var settings = await applicationSettingsRepository.GetOrCreateDefaultAsync(cancellationToken);
            settings.MarkPasswordChanged();
            await applicationSettingsRepository.UpdateAsync(settings, cancellationToken);
        }
        catch
        {
            // Settings update is best-effort — never block the password change itself.
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        tokenVersionCache.Invalidate(user.Id);

        await auditService.LogAsync(
            action: AuditAction.PasswordChanged,
            entityType: "User",
            description: $"Password changed by self. TokenVersion: {previousVersion}→{user.TokenVersion}.",
            userId: user.Id,
            actorName: user.DisplayName,
            entityId: user.Id.ToString(),
            cancellationToken: cancellationToken);

        foreach (var token in activeResetTokens)
        {
            await auditService.LogAsync(
                action: AuditAction.PasswordResetTokenRevoked,
                entityType: "PasswordResetToken",
                description: $"Reset token revoked. Reason: {PasswordResetTokenRevocationReason.PasswordChanged}.",
                userId: user.Id,
                actorName: user.DisplayName,
                entityId: token.Id.ToString(),
                cancellationToken: cancellationToken);
        }

        return Result.Success();
    }
}

