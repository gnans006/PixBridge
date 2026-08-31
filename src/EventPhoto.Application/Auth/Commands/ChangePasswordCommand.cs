using EventPhoto.Application.Common.Interfaces;
using EventPhoto.Domain.Common;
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
        await userRepository.UpdateAsync(user, cancellationToken);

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
        return Result.Success();
    }
}
