namespace EventPhoto.Domain.Exceptions;

/// <summary>
/// Thrown when the authenticated principal lacks permission to perform the requested operation.
/// Maps to HTTP 403 Forbidden in <see cref="EventPhoto.Api.Middleware.GlobalExceptionMiddleware"/>.
/// </summary>
public sealed class ForbiddenException(string message) : DomainException(message);
