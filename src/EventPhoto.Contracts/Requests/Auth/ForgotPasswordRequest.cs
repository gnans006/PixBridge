namespace EventPhoto.Contracts.Requests.Auth;

/// <summary>
/// Request body for the forgot-password endpoint.
/// </summary>
/// <param name="Email">The account email address.</param>
public sealed record ForgotPasswordRequest(string Email);
