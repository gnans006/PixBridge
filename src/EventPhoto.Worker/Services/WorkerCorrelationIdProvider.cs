using EventPhoto.Application.Common.Interfaces;

namespace EventPhoto.Worker.Services;

/// <summary>
/// Correlation ID provider for Worker background job scopes.
/// Starts as "unknown" — job dispatchers call <see cref="Set"/> with
/// <c>JOB-{jobId}</c> before dispatching MediatR commands so every
/// log entry for that job is traceable.
/// </summary>
public sealed class WorkerCorrelationIdProvider : ICorrelationIdProvider
{
    private string _correlationId = "unknown";

    /// <inheritdoc />
    public string CorrelationId => _correlationId;

    /// <inheritdoc />
    public void Set(string correlationId) =>
        _correlationId = string.IsNullOrWhiteSpace(correlationId) ? "unknown" : correlationId;
}
