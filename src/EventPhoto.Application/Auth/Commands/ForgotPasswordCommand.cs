using EventPhoto.Application.Common.Interfaces;
using EventPhoto.Domain.Common;
using EventPhoto.Domain.Entities;
using EventPhoto.Domain.Interfaces;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;

namespace EventPhoto.Application.Auth.Commands;

/// <summary>
/// Requests a password reset link for the given email address.
/// Per security requirements this command ALWAYS succeeds from the caller's perspective —
/// user existence, account state, and email delivery failures are never surfaced to the caller.
/// </summary>
public sealed record ForgotPasswordCommand(
    string Email,
    string? RequestedFromIp,
    string? RequestedUserAgent) : IRequest<Result>;

public sealed class ForgotPasswordCommandValidator : AbstractValidator<ForgotPasswordCommand>
{
    public ForgotPasswordCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(255);
    }
}

public sealed class ForgotPasswordCommandHandler(
    IUserRepository userRepository,
    IPasswordResetTokenRepository tokenRepository,
    IPasswordResetTokenService tokenService,
    IEmailService emailService,
    IUrlGenerationService urlGenerationService,
    IAuditService auditService,
    IUnitOfWork unitOfWork,
    ILogger<ForgotPasswordCommandHandler> logger)
    : IRequestHandler<ForgotPasswordCommand, Result>
{
    private static readonly TimeSpan TokenTtl = TimeSpan.FromMinutes(15);

    public async Task<Result> Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByEmailAsync(request.Email, cancellationToken);

        // User-enumeration guard: a missing/inactive account takes the exact same code path
        // and returns the exact same generic success — nothing distinguishes it externally.
        if (user is null || !user.IsActive)
        {
            logger.LogInformation("FORGOT_PASSWORD_NO_OP | Email lookup did not yield an active account (generic response returned)");
            return Result.Success();
        }

        // FEATURE #1 — Single Active Reset Token: any previously issued, still-active token
        // for this user is revoked before a new one is created. Only the newest link is valid.
        var activeTokens = await tokenRepository.GetActiveTokensForUserAsync(user.Id, cancellationToken);
        foreach (var existingToken in activeTokens)
        {
            existingToken.Revoke(PasswordResetTokenRevocationReason.NewTokenIssued);
            await tokenRepository.UpdateAsync(existingToken, cancellationToken);
        }

        var rawToken = tokenService.GenerateToken();
        var tokenHash = tokenService.HashToken(rawToken);

        var resetToken = PasswordResetToken.Create(
            user.Id,
            tokenHash,
            TokenTtl,
            request.RequestedFromIp,
            request.RequestedUserAgent);

        await tokenRepository.AddAsync(resetToken, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        foreach (var revoked in activeTokens)
        {
            await auditService.LogAsync(
                action: AuditAction.PasswordResetTokenRevoked,
                entityType: "PasswordResetToken",
                description: $"Reset token revoked. Reason: {PasswordResetTokenRevocationReason.NewTokenIssued}.",
                userId: user.Id,
                actorName: user.DisplayName,
                entityId: revoked.Id.ToString(),
                cancellationToken: cancellationToken);
        }

        await auditService.LogAsync(
            action: AuditAction.PasswordResetRequested,
            entityType: "User",
            description: $"Password reset requested. IP={request.RequestedFromIp ?? "unknown"}. UserAgent={request.RequestedUserAgent ?? "unknown"}.",
            userId: user.Id,
            actorName: user.DisplayName,
            entityId: user.Id.ToString(),
            cancellationToken: cancellationToken);

        var baseUrl = await urlGenerationService.GetPublicBaseUrlAsync(cancellationToken);
        var resetLink = $"{baseUrl}/reset-password?token={rawToken}";
        var emailBody = EmailTemplates.PasswordReset(resetLink, (int)TokenTtl.TotalMinutes);

        var sendResult = await emailService.SendAsync(
            user.Email,
            "Reset Your PixBridge Password",
            emailBody,
            cancellationToken);

        if (sendResult.Success)
        {
            await auditService.LogAsync(
                action: AuditAction.PasswordResetEmailSent,
                entityType: "User",
                description: "Password reset email dispatched successfully.",
                userId: user.Id,
                actorName: user.DisplayName,
                entityId: user.Id.ToString(),
                cancellationToken: cancellationToken);
        }
        else
        {
            // FEATURE #3 — Email Failure Auditing: the token still exists and remains valid
            // (the user can ask support, or retry once the rate-limit window allows). Failure
            // is fully auditable/diagnosable without ever being surfaced to the caller.
            logger.LogError(
                "PASSWORD_RESET_EMAIL_FAILED | UserId={UserId} | FailureType={FailureType} | FailureMessage={FailureMessage}",
                user.Id, sendResult.FailureType, sendResult.FailureMessage);

            await auditService.LogAsync(
                action: AuditAction.PasswordResetEmailFailed,
                entityType: "User",
                description: $"Password reset email failed. FailureType={sendResult.FailureType}. FailureMessage={sendResult.FailureMessage}.",
                userId: user.Id,
                actorName: user.DisplayName,
                entityId: user.Id.ToString(),
                cancellationToken: cancellationToken);
        }

        // Always success, regardless of email outcome — see GenericSuccessMessage/class remarks.
        return Result.Success();
    }
}
