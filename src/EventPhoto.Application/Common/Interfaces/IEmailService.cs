namespace EventPhoto.Application.Common.Interfaces;

/// <summary>
/// The outcome of an email send attempt, including a classified failure type for
/// operational auditing without exposing failure details to end users.
/// </summary>
/// <param name="Success">Whether the message was accepted by the SMTP server.</param>
/// <param name="FailureType">A coarse classification of the failure (e.g. <c>SmtpAuthenticationFailure</c>, <c>SmtpTimeout</c>, <c>ConnectionRefused</c>, <c>TlsFailure</c>, <c>Unknown</c>), or <see langword="null"/> on success.</param>
/// <param name="FailureMessage">The underlying exception message, for diagnostics/audit only — never shown to end users.</param>
public sealed record EmailSendResult(bool Success, string? FailureType = null, string? FailureMessage = null)
{
    /// <summary>Creates a successful result.</summary>
    public static EmailSendResult Ok() => new(true);

    /// <summary>Creates a failed result with a classified failure type.</summary>
    public static EmailSendResult Failed(string failureType, string failureMessage) => new(false, failureType, failureMessage);
}

/// <summary>
/// Sends transactional emails (password reset, security notifications) over SMTP.
/// Implementations must never throw — failures are reported via <see cref="EmailSendResult"/>
/// so callers can audit them without disrupting the caller's own success response.
/// </summary>
public interface IEmailService
{
    /// <summary>Sends an HTML email. Never throws — failures are captured in the returned result.</summary>
    Task<EmailSendResult> SendAsync(string toAddress, string subject, string htmlBody, CancellationToken cancellationToken = default);
}
