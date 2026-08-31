using EventPhoto.Application.Common.Interfaces;

namespace EventPhoto.Api.Services;

/// <summary>
/// Scoped correlation ID provider for HTTP requests.
/// Populated by <see cref="EventPhoto.Api.Middleware.CorrelationIdMiddleware"/> at the start of each request.
/// </summary>
public sealed class CorrelationIdProvider : ICorrelationIdProvider
{
    private string _correlationId = "unknown";

    /// <inheritdoc />
    public string CorrelationId => _correlationId;

    /// <inheritdoc />
    public void Set(string correlationId) =>
        _correlationId = string.IsNullOrWhiteSpace(correlationId) ? "unknown" : correlationId;
}
