namespace EventPhoto.Domain.Exceptions;

/// <summary>
/// Thrown when a create or update operation conflicts with existing data
/// (e.g. duplicate name, optimistic concurrency violation).
/// Maps to HTTP 409 Conflict in <see cref="EventPhoto.Api.Middleware.GlobalExceptionMiddleware"/>.
/// </summary>
public sealed class ConflictException(string message) : DomainException(message);
