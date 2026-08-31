namespace EventPhoto.Application.Common.Interfaces;

/// <summary>
/// Provides and stores the correlation identifier for the current request or job.
/// Scoped lifetime — one instance per HTTP request (or per Worker job scope).
/// </summary>
public interface ICorrelationIdProvider
{
    /// <summary>Gets the current correlation identifier (e.g. REQ-3F2A... or JOB-{id}).</summary>
    string CorrelationId { get; }

    /// <summary>Sets the correlation identifier. Called once by <c>CorrelationIdMiddleware</c> or Worker job dispatcher.</summary>
    void Set(string correlationId);
}
