using EventPhoto.Application.Auth.Commands;
using EventPhoto.Application.Common.Interfaces;
using EventPhoto.Contracts.Common;
using EventPhoto.Contracts.Requests.Auth;
using EventPhoto.Contracts.Responses.Auth;
using EventPhoto.Domain.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EventPhoto.Api.Controllers;

/// <summary>
/// Handles administrator authentication and profile endpoints.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public sealed class AuthController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ISecurityLogger _securityLogger;
    private readonly ICorrelationIdProvider _correlationIdProvider;

    /// <summary>
    /// Initializes a new instance of the <see cref="AuthController"/> class.
    /// </summary>
    public AuthController(
        IMediator mediator,
        ISecurityLogger securityLogger,
        ICorrelationIdProvider correlationIdProvider)
    {
        _mediator = mediator;
        _securityLogger = securityLogger;
        _correlationIdProvider = correlationIdProvider;
    }

    /// <summary>
    /// Authenticates an administrator and returns a JWT access token.
    /// </summary>
    /// <param name="request">The login request payload.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A login response wrapped in the standard API envelope.</returns>
    [HttpPost("login")]
    [AllowAnonymous]
    [Microsoft.AspNetCore.RateLimiting.EnableRateLimiting("login")]
    [ProducesResponseType(typeof(ApiResponse<LoginResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<LoginResponse>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
    {
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
        var correlationId = _correlationIdProvider.CorrelationId;

        var result = await _mediator.Send(new LoginCommand(request.Username, request.Password), cancellationToken);

        if (result.IsFailure)
        {
            _securityLogger.LogLoginFailure(request.Username, ip, result.Error, correlationId);
            return Unauthorized(ApiResponse<LoginResponse>.Fail(result.Error));
        }

        _securityLogger.LogLoginSuccess(request.Username, ip, correlationId);
        return Ok(ApiResponse<LoginResponse>.Ok(result.Value));
    }

    /// <summary>
    /// Changes the authenticated administrator password.
    /// </summary>
    /// <param name="request">The password change request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An empty success envelope when the password change succeeds.</returns>
    [HttpPost("change-password")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request, CancellationToken cancellationToken)
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized(ApiResponse.Fail("Authenticated user identifier is missing."));
        }

        var result = await _mediator.Send(
            new ChangePasswordCommand(userId, request.CurrentPassword, request.NewPassword, request.ConfirmNewPassword),
            cancellationToken);

        if (result.IsFailure)
        {
            return BadRequest(ApiResponse.Fail(result.Error));
        }

        return Ok(ApiResponse.Ok());
    }

    /// <summary>
    /// Returns the currently authenticated user profile.
    /// </summary>
    /// <returns>The caller profile details.</returns>
    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public IActionResult Me()
    {
        return Ok(ApiResponse<object>.Ok(new
        {
            id = User.FindFirstValue(ClaimTypes.NameIdentifier),
            username = User.FindFirstValue(ClaimTypes.Name),
            role = User.FindFirstValue(ClaimTypes.Role)
        }));
    }

    /// <summary>
    /// Logs the current user out everywhere by invalidating their token version.
    /// Because this design has no per-device session state, this always logs the user
    /// out of every device/browser, not just the one that called this endpoint.
    /// </summary>
    [HttpPost("logout")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Logout(CancellationToken cancellationToken)
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized(ApiResponse.Fail("Authenticated user identifier is missing."));
        }

        var result = await _mediator.Send(new LogoutCommand(userId), cancellationToken);
        if (result.IsFailure)
        {
            return Unauthorized(ApiResponse.Fail(result.Error));
        }

        return Ok(ApiResponse.Ok());
    }

    /// <summary>
    /// Requests a password reset link for the given email. Always returns a generic success
    /// response regardless of whether the account exists — prevents user enumeration.
    /// </summary>
    [HttpPost("forgot-password")]
    [AllowAnonymous]
    [Microsoft.AspNetCore.RateLimiting.EnableRateLimiting("forgot-password")]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request, CancellationToken cancellationToken)
    {
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
        var userAgent = Request.Headers.UserAgent.ToString();

        await _mediator.Send(new ForgotPasswordCommand(request.Email, ip, userAgent), cancellationToken);

        // Always the same response regardless of outcome — see ForgotPasswordCommandHandler remarks.
        return Ok(ApiResponse<string>.Ok("If an account exists, password reset instructions have been sent."));
    }

    /// <summary>
    /// Completes a password reset using a token issued via <see cref="ForgotPassword"/>.
    /// </summary>
    [HttpPost("reset-password")]
    [AllowAnonymous]
    [Microsoft.AspNetCore.RateLimiting.EnableRateLimiting("reset-password")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request, CancellationToken cancellationToken)
    {
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
        var userAgent = Request.Headers.UserAgent.ToString();

        var result = await _mediator.Send(
            new ResetPasswordCommand(request.Token, request.NewPassword, request.ConfirmNewPassword, ip, userAgent),
            cancellationToken);

        if (result.IsFailure)
        {
            return BadRequest(ApiResponse.Fail(result.Error));
        }

        return Ok(ApiResponse.Ok());
    }

    /// <summary>
    /// Issues a fresh JWT for the currently authenticated user without re-entering credentials.
    /// The incoming token must still be valid — expired tokens cannot be refreshed.
    /// Call this endpoint when the token is within the refresh threshold window (e.g. 10 min before expiry).
    /// </summary>
    [HttpPost("refresh")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<LoginResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Refresh(
        [FromServices] IUserRepository userRepository,
        [FromServices] IJwtTokenService jwtTokenService,
        CancellationToken cancellationToken)
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdClaim, out var userId))
            return Unauthorized(ApiResponse.Fail("Authenticated user identifier is missing."));

        var user = await userRepository.GetByIdAsync(userId, cancellationToken);
        if (user is null || !user.IsActive)
            return Unauthorized(ApiResponse.Fail("User account not found or inactive."));

        var newToken = jwtTokenService.GenerateToken(user);
        var expiresAt = DateTimeOffset.UtcNow.AddHours(jwtTokenService.ExpiryHours);

        _securityLogger.LogLoginSuccess(user.Username,
            HttpContext.Connection.RemoteIpAddress?.ToString(),
            _correlationIdProvider.CorrelationId);

        return Ok(ApiResponse<LoginResponse>.Ok(
            new LoginResponse(newToken, user.Username, user.Role.ToString(), expiresAt)));
    }
}
