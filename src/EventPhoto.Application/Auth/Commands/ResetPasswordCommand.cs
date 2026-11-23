using EventPhoto.Application.Common.Interfaces;
using EventPhoto.Domain.Common;
using EventPhoto.Domain.Entities;
using EventPhoto.Domain.Exceptions;
using EventPhoto.Domain.Interfaces;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;

namespace EventPhoto.Application.Auth.Commands;

/// <summary>
/// Completes a password reset using a token issued by <see cref="ForgotPasswordCommand"/>.
/// </summary>
public sealed record ResetPasswordCommand(
    string Token,
    string NewPassword,
    string ConfirmNewPassword,
    string? RequestedFromIp,
    string? RequestedUserAgent) : IRequest<Result>;

public sealed class ResetPasswordCommandValidator : AbstractValidator<ResetPasswordCommand>
{
    public ResetPasswordCommandValidator()
    {
        RuleFor(x => x.Token).NotEmpty();
        RuleFor(x => x.NewPassword).NotEmpty().MinimumLength(12).MaximumLength(128)
            .Matches("[A-Z]").WithMessage("Password must contain at least one uppercase letter.")
            .Matches("[a-z]").WithMessage("Password must contain at least one lowercase letter.")
            .Matches("[0-9]").WithMessage("Password must contain at least one digit.")
            .Matches("[^a-zA-Z0-9]").WithMessage("Password must contain at least one special character.");
        RuleFor(x => x).Must(x => x.NewPassword == x.ConfirmNewPassword)
            .WithMessage("New password and confirmation do not match.");
    }
}

public sealed class ResetPasswordCommandHandler(
    IUserRepository userRepository,
    IPasswordResetTokenRepository tokenRepository,
    IPasswordResetTokenService tokenService,
    IPasswordHasher passwordHasher,
    IEmailService emailService,
    IUserTokenVersionCacheService tokenVersionCache,
    IAuditService auditService,
    IUnitOfWork unitOfWork,
    ILogger<ResetPasswordCommandHandler> logger)
    : IRequestHandler<ResetPasswordCommand, Result>
{
    private const string InvalidTokenError = "This password reset link is invalid or has expired.";

    public async Task<Result> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
    {
        var tokenHash = tokenService.HashToken(request.Token);
        var resetToken = await tokenRepository.GetByTokenHashAsync(tokenHash, cancellationToken);

        if (resetToken is null)
        {
            await auditService.LogAsync(
                action: AuditAction.PasswordResetValidationFailed,
                entityType: "PasswordResetToken",
                description: "Reset attempted with a token hash that does not exist.",
                cancellationToken: cancellationToken);
            return Result.Failure(InvalidTokenError);
        }

        if (resetToken.UsedAtUtc is not null)
        {
            // FEATURE #2 — a token that is already marked used was consumed by an earlier,
            // successful request. This request is necessarily a replay (two tabs, retried
            // double-submit, or an attacker resubmitting a captured link).
            await auditService.LogAsync(
                action: AuditAction.PasswordResetTokenReplayAttempt,
                entityType: "PasswordResetToken",
                description: $"Replay attempt: token already used at {resetToken.UsedAtUtc:O}.",
                userId: resetToken.UserId,
                entityId: resetToken.Id.ToString(),
                cancellationToken: cancellationToken);
            return Result.Failure(InvalidTokenError);
        }

        if (resetToken.RevokedAtUtc is not null)
        {
            await auditService.LogAsync(
                action: AuditAction.PasswordResetValidationFailed,
                entityType: "PasswordResetToken",
                description: $"Reset attempted with a revoked token. Reason={resetToken.RevocationReason}.",
                userId: resetToken.UserId,
                entityId: resetToken.Id.ToString(),
                cancellationToken: cancellationToken);
            return Result.Failure(InvalidTokenError);
        }

        if (resetToken.ExpiresAtUtc <= DateTimeOffset.UtcNow)
        {
            await auditService.LogAsync(
                action: AuditAction.PasswordResetTokenExpired,
                entityType: "PasswordResetToken",
                description: $"Reset attempted with a token that expired at {resetToken.ExpiresAtUtc:O}.",
                userId: resetToken.UserId,
                entityId: resetToken.Id.ToString(),
                cancellationToken: cancellationToken);
            return Result.Failure(InvalidTokenError);
        }

        var user = await userRepository.GetByIdAsync(resetToken.UserId, cancellationToken);
        if (user is null || !user.IsActive)
        {
            await auditService.LogAsync(
                action: AuditAction.PasswordResetFailed,
                entityType: "PasswordResetToken",
                description: "Reset token is valid but the associated user no longer exists or is inactive.",
                userId: resetToken.UserId,
                entityId: resetToken.Id.ToString(),
                cancellationToken: cancellationToken);
            return Result.Failure(InvalidTokenError);
        }

        // FEATURE #2 — ATOMIC TOKEN CONSUMPTION.
        // resetToken is EF-tracked with the row's `xmin` value captured at the read above.
        // MarkUsed() sets UsedAtUtc in memory; SaveChangesAsync issues
        //   UPDATE ... WHERE id = @id AND xmin = @capturedXmin
        // If a concurrent request already updated this same row between our read and write
        // (e.g. a parallel tab consuming the same token), the WHERE clause matches zero rows,
        // EF Core detects affected-rows=0, and throws DbUpdateConcurrencyException — translated
        // by AppDbContext to ConflictException so this layer has no EF Core dependency — this
        // request loses the race and must be treated as a replay, not retried blindly.
        resetToken.MarkUsed();
        user.ChangePassword(passwordHasher.Hash(request.NewPassword));

        var previousVersion = user.TokenVersion;
        user.BumpTokenVersion();

        await tokenRepository.UpdateAsync(resetToken, cancellationToken);
        await userRepository.UpdateAsync(user, cancellationToken);

        try
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (ConflictException ex)
        {
            logger.LogWarning(ex,
                "PASSWORD_RESET_TOKEN_REPLAY | TokenId={TokenId} | UserId={UserId} | Concurrent consumption detected",
                resetToken.Id, resetToken.UserId);

            await auditService.LogAsync(
                action: AuditAction.PasswordResetTokenReplayAttempt,
                entityType: "PasswordResetToken",
                description: "Replay attempt detected via optimistic concurrency conflict (xmin mismatch) — another request consumed this token first.",
                userId: resetToken.UserId,
                entityId: resetToken.Id.ToString(),
                cancellationToken: cancellationToken);

            return Result.Failure(InvalidTokenError);
        }

        tokenVersionCache.Invalidate(user.Id);

        // FEATURE #1 — revoke any other active tokens for this user now that one has been
        // successfully consumed (defensive: normally at most one exists, but a token issued
        // by a different flow — e.g. an admin-triggered reset — could still be outstanding).
        var otherActiveTokens = await tokenRepository.GetActiveTokensForUserAsync(user.Id, cancellationToken);
        foreach (var other in otherActiveTokens)
        {
            other.Revoke(PasswordResetTokenRevocationReason.PasswordResetCompleted);
            await tokenRepository.UpdateAsync(other, cancellationToken);

            await auditService.LogAsync(
                action: AuditAction.PasswordResetTokenRevoked,
                entityType: "PasswordResetToken",
                description: $"Reset token revoked. Reason: {PasswordResetTokenRevocationReason.PasswordResetCompleted}.",
                userId: user.Id,
                actorName: user.DisplayName,
                entityId: other.Id.ToString(),
                cancellationToken: cancellationToken);
        }
        if (otherActiveTokens.Count > 0)
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }

        await auditService.LogAsync(
            action: AuditAction.PasswordResetCompleted,
            entityType: "User",
            description: $"Password reset completed via token. TokenVersion: {previousVersion}→{user.TokenVersion}. IP={request.RequestedFromIp ?? "unknown"}.",
            userId: user.Id,
            actorName: user.DisplayName,
            entityId: user.Id.ToString(),
            cancellationToken: cancellationToken);

        var notificationBody = EmailTemplates.PasswordChangedNotification(
            DateTimeOffset.UtcNow, request.RequestedFromIp, request.RequestedUserAgent);

        var sendResult = await emailService.SendAsync(
            user.Email,
            "Your PixBridge password was changed",
            notificationBody,
            cancellationToken);

        if (!sendResult.Success)
        {
            logger.LogError(
                "PASSWORD_CHANGED_NOTIFICATION_FAILED | UserId={UserId} | FailureType={FailureType} | FailureMessage={FailureMessage}",
                user.Id, sendResult.FailureType, sendResult.FailureMessage);

            await auditService.LogAsync(
                action: AuditAction.PasswordResetEmailFailed,
                entityType: "User",
                description: $"Password-changed notification email failed. FailureType={sendResult.FailureType}. FailureMessage={sendResult.FailureMessage}.",
                userId: user.Id,
                actorName: user.DisplayName,
                entityId: user.Id.ToString(),
                cancellationToken: cancellationToken);
        }

        return Result.Success();
    }
}
