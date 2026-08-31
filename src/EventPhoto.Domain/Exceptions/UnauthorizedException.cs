namespace EventPhoto.Domain.Exceptions;

/// <summary>
/// Thrown when an operation requires authentication but no valid identity is present.
/// Maps to HTTP 401 Unauthorized in <see cref="EventPhoto.Api.Middleware.GlobalExceptionMiddleware"/>.
/// </summary>
public sealed class UnauthorizedException(string message) : DomainException(message);
