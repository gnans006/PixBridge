namespace EventPhoto.Application.Auth;

/// <summary>
/// HTML templates for password-recovery transactional emails.
/// Kept as plain string builders — no templating engine dependency, and no Infrastructure
/// reference needed since this is pure string-building with no SMTP concerns.
/// </summary>
public static class EmailTemplates
{
    /// <summary>Builds the "reset your password" email body.</summary>
    /// <param name="resetLink">The fully-qualified reset link, including the raw (unhashed) token.</param>
    /// <param name="expiryMinutes">How many minutes the link remains valid.</param>
    public static string PasswordReset(string resetLink, int expiryMinutes) => $$"""
        <!DOCTYPE html>
        <html>
        <body style="font-family: Arial, sans-serif; background:#f4f4f7; padding:24px; color:#1f2430;">
          <div style="max-width:480px;margin:0 auto;background:#ffffff;border-radius:8px;padding:32px;">
            <h2 style="margin-top:0;">Reset Your PixBridge Password</h2>
            <p>Hello,</p>
            <p>A request was received to reset the password for your PixBridge account.</p>
            <p style="text-align:center;margin:32px 0;">
              <a href="{{resetLink}}" style="background:#3b5bfd;color:#ffffff;text-decoration:none;padding:12px 24px;border-radius:6px;display:inline-block;">
                Reset Password
              </a>
            </p>
            <p>Or copy and paste this link into your browser:</p>
            <p style="word-break:break-all;color:#555;">{{resetLink}}</p>
            <p>This link expires in <strong>{{expiryMinutes}} minutes</strong>.</p>
            <p>If you did not request this password reset, you may safely ignore this email — your password will not be changed.</p>
            <hr style="border:none;border-top:1px solid #eee;margin:24px 0;" />
            <p style="color:#999;font-size:12px;">PixBridge Studio OS</p>
          </div>
        </body>
        </html>
        """;

    /// <summary>Builds the "your password was changed" security notification email body.</summary>
    public static string PasswordChangedNotification(DateTimeOffset timestampUtc, string? ipAddress, string? userAgent) => $$"""
        <!DOCTYPE html>
        <html>
        <body style="font-family: Arial, sans-serif; background:#f4f4f7; padding:24px; color:#1f2430;">
          <div style="max-width:480px;margin:0 auto;background:#ffffff;border-radius:8px;padding:32px;">
            <h2 style="margin-top:0;">Your PixBridge password was changed</h2>
            <p>Your PixBridge password was changed successfully.</p>
            <table style="width:100%;border-collapse:collapse;margin:16px 0;font-size:13px;color:#555;">
              <tr><td style="padding:4px 0;">Time (UTC):</td><td>{{timestampUtc:yyyy-MM-dd HH:mm:ss}} UTC</td></tr>
              <tr><td style="padding:4px 0;">IP address:</td><td>{{ipAddress ?? "unknown"}}</td></tr>
              <tr><td style="padding:4px 0;">Browser/Device:</td><td>{{userAgent ?? "unknown"}}</td></tr>
            </table>
            <p><strong>If you did not perform this action, please contact your administrator immediately.</strong></p>
            <hr style="border:none;border-top:1px solid #eee;margin:24px 0;" />
            <p style="color:#999;font-size:12px;">PixBridge Studio OS</p>
          </div>
        </body>
        </html>
        """;
}
