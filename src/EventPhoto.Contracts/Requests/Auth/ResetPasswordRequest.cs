namespace EventPhoto.Contracts.Requests.Auth;

/// <summary>
/// Request body for the reset-password endpoint.
/// </summary>
/// <param name="Token">The raw reset token from the emailed link (never the hash).</param>
/// <param name="NewPassword">The new password.</param>
/// <param name="ConfirmNewPassword">Confirmation of the new password.</param>
public sealed record ResetPasswordRequest(string Token, string NewPassword, string ConfirmNewPassword);
