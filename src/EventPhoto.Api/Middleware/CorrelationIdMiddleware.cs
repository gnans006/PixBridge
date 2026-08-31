using EventPhoto.Application.Common.Interfaces;
using Serilog.Context;

namespace EventPhoto.Api.Middleware;

/// <summary>
/// Assigns a unique correlation identifier to every inbound request.
///
/// <para>Format: <c>REQ-{GUID-32-uppercase}</c> (e.g. <c>REQ-3F2A1B4C8E5D4F1A9C2B7E6D0A3F8C1E</c>).</para>
///
/// <para>Pipeline position: must be registered <b>first</b> — before
/// <c>UseSerilogRequestLogging</c> and <c>GlobalExceptionMiddleware</c> — so that
/// the correlation ID is available in all log entries for the request lifetime.</para>
///
/// <para>Inbound <c>X-Correlation-Id</c> header is honoured when present
/// (supports forwarding from upstream proxies or load balancers).</para>
/// </summary>
public sealed class CorrelationIdMiddleware(RequestDelegate next)
{
    private const string HeaderName = "X-Correlation-Id";

    /// <summary>Executes the middleware.</summary>
    public async Task InvokeAsync(HttpContext context, ICorrelationIdProvider correlationIdProvider)
    {
        // Accept forwarded correlation ID from upstream, otherwise generate a new one
        var correlationId = context.Request.Headers[HeaderName].FirstOrDefault();
        if (string.IsNullOrWhiteSpace(correlationId))
        {
            correlationId = $"REQ-{Guid.NewGuid():N}".ToUpperInvariant();
        }

        correlationIdProvider.Set(correlationId);

        // Push into Serilog LogContext so every log entry for this request includes it.
        // The using block ensures the property is popped after the request completes —
        // prevents bleeding into the next request's log scope.
        using (LogContext.PushProperty("CorrelationId", correlationId))
        {
            // Add to response headers so clients and proxies can correlate
            context.Response.OnStarting(() =>
            {
                context.Response.Headers[HeaderName] = correlationId;
                return Task.CompletedTask;
            });

            await next(context);
        }
    }
}
