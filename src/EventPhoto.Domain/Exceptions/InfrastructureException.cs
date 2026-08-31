namespace EventPhoto.Domain.Exceptions;

/// <summary>
/// Thrown when a downstream infrastructure dependency (database, AI service, file system, etc.)
/// is unavailable or returns an unrecoverable error.
/// Maps to HTTP 503 Service Unavailable in <see cref="EventPhoto.Api.Middleware.GlobalExceptionMiddleware"/>.
/// </summary>
public sealed class InfrastructureException : Exception
{
    /// <summary>Initializes a new instance with a user-facing message.</summary>
    public InfrastructureException(string message) : base(message) { }

    /// <summary>Initializes a new instance wrapping an inner exception.</summary>
    public InfrastructureException(string message, Exception innerException)
        : base(message, innerException) { }
}
