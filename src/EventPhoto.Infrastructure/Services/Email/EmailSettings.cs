namespace EventPhoto.Infrastructure.Services.Email;

/// <summary>
/// Strongly-typed SMTP configuration. Bound from the <c>Email</c> section of
/// <c>appsettings.json</c>. Works with any standard SMTP relay (Office365, Gmail,
/// SendGrid, Brevo, self-hosted) — only connection details differ, not code.
/// </summary>
public sealed class EmailSettings
{
    /// <summary>Configuration section key.</summary>
    public const string Section = "Email";

    /// <summary>SMTP host name (e.g. <c>smtp.office365.com</c>, <c>smtp.sendgrid.net</c>).</summary>
    public string Host { get; set; } = string.Empty;

    /// <summary>SMTP port (587 for STARTTLS, 465 for implicit TLS).</summary>
    public int Port { get; set; } = 587;

    /// <summary>Whether to negotiate TLS. Should be <see langword="true"/> for all providers in production.</summary>
    public bool UseTls { get; set; } = true;

    /// <summary>SMTP authentication username.</summary>
    public string Username { get; set; } = string.Empty;

    /// <summary>SMTP authentication password or API key.</summary>
    public string Password { get; set; } = string.Empty;

    /// <summary>Display name used as the email sender (e.g. "PixBridge Studio OS").</summary>
    public string SenderName { get; set; } = "PixBridge Studio OS";

    /// <summary>From address used for outgoing mail.</summary>
    public string SenderAddress { get; set; } = string.Empty;

    /// <summary>Connection/send timeout in seconds.</summary>
    public int TimeoutSeconds { get; set; } = 15;

    /// <summary>
    /// Gets a value indicating whether enough configuration is present to attempt sending.
    /// Used to fail fast with a clear classification instead of a confusing SMTP exception
    /// when a self-hosted studio hasn't configured email yet.
    /// </summary>
    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(Host) &&
        !string.IsNullOrWhiteSpace(SenderAddress);
}
