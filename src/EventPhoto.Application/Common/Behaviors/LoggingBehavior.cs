using EventPhoto.Application.Common.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace EventPhoto.Application.Common.Behaviors;

/// <summary>
/// MediatR pipeline behavior that logs every request's lifecycle:
/// started, completed (with duration), slow-request warning, and failure.
///
/// <para>All log entries include <c>CorrelationId</c> and <c>UserId</c> for full traceability.
/// Request object properties are never serialized — only the request type name is logged
/// to prevent sensitive data (passwords, selfie bytes, tokens) from leaking into logs.</para>
/// </summary>
/// <typeparam name="TRequest">The request type.</typeparam>
/// <typeparam name="TResponse">The response type.</typeparam>
public sealed class LoggingBehavior<TRequest, TResponse>(
    ILogger<LoggingBehavior<TRequest, TResponse>> logger,
    ICorrelationIdProvider correlationIdProvider,
    ICurrentUserService currentUser)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private const int SlowRequestThresholdMs = 500;

    /// <inheritdoc />
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;
        var correlationId = correlationIdProvider.CorrelationId;
        var userId = currentUser.UserId;

        logger.LogInformation(
            "Request started {RequestType} | CorrelationId={CorrelationId} | UserId={UserId}",
            requestName, correlationId, userId);

        var sw = Stopwatch.StartNew();
        TResponse response;

        try
        {
            response = await next();
        }
        catch (Exception ex)
        {
            sw.Stop();
            logger.LogError(
                ex,
                "Request failed {RequestType} after {ElapsedMs}ms | ExceptionType={ExceptionType} | CorrelationId={CorrelationId} | UserId={UserId}",
                requestName, sw.ElapsedMilliseconds, ex.GetType().Name, correlationId, userId);
            throw;
        }

        sw.Stop();

        if (sw.ElapsedMilliseconds > SlowRequestThresholdMs)
        {
            logger.LogWarning(
                "Slow request {RequestType} took {ElapsedMs}ms (threshold={ThresholdMs}ms) | CorrelationId={CorrelationId} | UserId={UserId}",
                requestName, sw.ElapsedMilliseconds, SlowRequestThresholdMs, correlationId, userId);
        }
        else
        {
            logger.LogInformation(
                "Request completed {RequestType} in {ElapsedMs}ms | CorrelationId={CorrelationId} | UserId={UserId}",
                requestName, sw.ElapsedMilliseconds, correlationId, userId);
        }

        return response;
    }
}

