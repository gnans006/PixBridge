using EventPhoto.Application.Common.Interfaces;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;

namespace EventPhoto.Infrastructure.Services.Email;

/// <summary>
/// SMTP-based <see cref="IEmailService"/> implementation using MailKit. Works uniformly
/// against Office365, Gmail, SendGrid, Brevo, or any self-hosted SMTP relay — these differ
/// only by host/port/credentials, which come entirely from <see cref="EmailSettings"/>.
/// Never throws: every failure is caught, classified, and returned as a failed
/// <see cref="EmailSendResult"/> so callers (e.g. forgot-password) can audit it without
/// disrupting their own response to the caller.
/// </summary>
public sealed class SmtpEmailService(IOptions<EmailSettings> options, ILogger<SmtpEmailService> logger) : IEmailService
{
    private readonly EmailSettings _settings = options.Value;

    /// <inheritdoc />
    public async Task<EmailSendResult> SendAsync(
        string toAddress,
        string subject,
        string htmlBody,
        CancellationToken cancellationToken = default)
    {
        if (!_settings.IsConfigured)
        {
            logger.LogWarning("EMAIL_NOT_CONFIGURED | Host or SenderAddress missing — skipping send to {ToAddress}", toAddress);
            return EmailSendResult.Failed("NotConfigured", "SMTP settings are not configured.");
        }

        try
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(_settings.SenderName, _settings.SenderAddress));
            message.To.Add(MailboxAddress.Parse(toAddress));
            message.Subject = subject;
            message.Body = new BodyBuilder { HtmlBody = htmlBody }.ToMessageBody();

            using var client = new SmtpClient
            {
                Timeout = _settings.TimeoutSeconds * 1000,
            };

            var secureSocketOptions = _settings.UseTls
                ? SecureSocketOptions.StartTls
                : SecureSocketOptions.None;

            await client.ConnectAsync(_settings.Host, _settings.Port, secureSocketOptions, cancellationToken);

            if (!string.IsNullOrWhiteSpace(_settings.Username))
            {
                await client.AuthenticateAsync(_settings.Username, _settings.Password, cancellationToken);
            }

            await client.SendAsync(message, cancellationToken);
            await client.DisconnectAsync(true, cancellationToken);

            return EmailSendResult.Ok();
        }
        catch (AuthenticationException ex)
        {
            logger.LogError(ex, "EMAIL_SEND_FAILED | Type=SmtpAuthenticationFailure | To={ToAddress}", toAddress);
            return EmailSendResult.Failed("SmtpAuthenticationFailure", ex.Message);
        }
        catch (SmtpCommandException ex)
        {
            logger.LogError(ex, "EMAIL_SEND_FAILED | Type=SmtpCommandError | To={ToAddress} | StatusCode={StatusCode}", toAddress, ex.StatusCode);
            return EmailSendResult.Failed("SmtpCommandError", ex.Message);
        }
        catch (SmtpProtocolException ex)
        {
            logger.LogError(ex, "EMAIL_SEND_FAILED | Type=SmtpProtocolError | To={ToAddress}", toAddress);
            return EmailSendResult.Failed("SmtpProtocolError", ex.Message);
        }
        catch (OperationCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            // MailKit surfaces socket timeouts as OperationCanceledException internally
            // even when the caller's token was never cancelled.
            logger.LogError(ex, "EMAIL_SEND_FAILED | Type=SmtpTimeout | To={ToAddress}", toAddress);
            return EmailSendResult.Failed("SmtpTimeout", ex.Message);
        }
        catch (System.Net.Sockets.SocketException ex)
        {
            logger.LogError(ex, "EMAIL_SEND_FAILED | Type=ConnectionRefused | To={ToAddress}", toAddress);
            return EmailSendResult.Failed("ConnectionRefused", ex.Message);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "EMAIL_SEND_FAILED | Type=Unknown | To={ToAddress}", toAddress);
            return EmailSendResult.Failed("Unknown", ex.Message);
        }
    }
}
