using EventPhoto.Application.Common.Interfaces;
using EventPhoto.Contracts.Common;
using EventPhoto.Domain.Exceptions;
using FluentValidation;
using System.Net;
using System.Text.Json;

namespace EventPhoto.Api.Middleware;

/// <summary>
/// Centralized exception handling middleware.
///
/// <para>Catches every unhandled exception in the request pipeline, maps it to a
/// standardised HTTP status code and <see cref="ApiResponse"/> error body, and writes a
/// structured log entry containing the correlation ID, user ID, request path, and
/// exception details. Stack traces are never included in client responses.</para>
///
/// <para><b>Pipeline position:</b> must be registered immediately after
/// <see cref="CorrelationIdMiddleware"/> and after <c>UseSerilogRequestLogging</c>
/// so the correlation ID is already in the Serilog LogContext when the error is logged.</para>
///
/// <para><b>Exception → HTTP mapping:</b></para>
/// <list type="table">
///   <item><see cref="ValidationException"/>         → 400 VALIDATION_FAILED</item>
///   <item><see cref="DomainException"/> (base)      → 400 DOMAIN_RULE_VIOLATION</item>
///   <item><see cref="UnauthorizedException"/>       → 401 UNAUTHORIZED</item>
///   <item><see cref="ForbiddenException"/>          → 403 FORBIDDEN</item>
///   <item><see cref="NotFoundException"/>           → 404 NOT_FOUND</item>
///   <item><see cref="ConflictException"/>           → 409 CONFLICT</item>
///   <item><see cref="BusinessRuleException"/>       → 409 BUSINESS_RULE_VIOLATION</item>
///   <item><see cref="SubscriptionEnforcementException"/> → 402 SUBSCRIPTION_LIMIT</item>
///   <item><see cref="InfrastructureException"/>    → 503 SERVICE_UNAVAILABLE</item>
///   <item><see cref="OperationCanceledException"/> → 499 REQUEST_CANCELLED (no log)</item>
///   <item>All others                               → 500 INTERNAL_ERROR</item>
/// </list>
/// </summary>
public sealed class GlobalExceptionMiddleware(
    RequestDelegate next,
    ILogger<GlobalExceptionMiddleware> logger)
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
    };

    /// <summary>Executes the middleware.</summary>
    public async Task InvokeAsync(
        HttpContext context,
        ICorrelationIdProvider correlationIdProvider,
        ISecurityLogger securityLogger)
    {
        try
        {
            await next(context);
        }
        catch (OperationCanceledException)
        {
            // Client disconnected — not a server error, no logging needed
            if (!context.Response.HasStarted)
            {
                context.Response.StatusCode = 499;
            }
        }
        catch (ValidationException ex)
        {
            var errors = ex.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(e => e.ErrorMessage).ToArray());

            logger.LogWarning(
                "Validation failed | CorrelationId={CorrelationId} | Path={Path} | Errors={ErrorCount}",
                correlationIdProvider.CorrelationId,
                context.Request.Path,
                ex.Errors.Count());

            await WriteErrorAsync(context, HttpStatusCode.BadRequest,
                ApiResponse.Problem("VALIDATION_FAILED", "One or more validation errors occurred.",
                    correlationIdProvider.CorrelationId, errors));
        }
        catch (UnauthorizedException ex)
        {
            securityLogger.LogUnauthorized(
                context.Request.Path, context.Request.Method,
                context.Connection.RemoteIpAddress?.ToString(),
                correlationIdProvider.CorrelationId);

            logger.LogWarning(
                "Unauthorized | CorrelationId={CorrelationId} | Path={Path} | Message={Message}",
                correlationIdProvider.CorrelationId,
                context.Request.Path,
                ex.Message);

            await WriteErrorAsync(context, HttpStatusCode.Unauthorized,
                ApiResponse.Problem("UNAUTHORIZED", ex.Message, correlationIdProvider.CorrelationId));
        }
        catch (ForbiddenException ex)
        {
            securityLogger.LogForbidden(
                context.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value,
                context.Request.Path, context.Request.Method,
                correlationIdProvider.CorrelationId);

            logger.LogWarning(
                "Forbidden | CorrelationId={CorrelationId} | Path={Path} | Message={Message}",
                correlationIdProvider.CorrelationId,
                context.Request.Path,
                ex.Message);

            await WriteErrorAsync(context, HttpStatusCode.Forbidden,
                ApiResponse.Problem("FORBIDDEN", ex.Message, correlationIdProvider.CorrelationId));
        }
        catch (NotFoundException ex)
        {
            logger.LogWarning(
                "Not found | CorrelationId={CorrelationId} | Path={Path} | Message={Message}",
                correlationIdProvider.CorrelationId,
                context.Request.Path,
                ex.Message);

            await WriteErrorAsync(context, HttpStatusCode.NotFound,
                ApiResponse.Problem("NOT_FOUND", ex.Message, correlationIdProvider.CorrelationId));
        }
        catch (ConflictException ex)
        {
            logger.LogWarning(
                "Conflict | CorrelationId={CorrelationId} | Path={Path} | Message={Message}",
                correlationIdProvider.CorrelationId,
                context.Request.Path,
                ex.Message);

            await WriteErrorAsync(context, HttpStatusCode.Conflict,
                ApiResponse.Problem("CONFLICT", ex.Message, correlationIdProvider.CorrelationId));
        }
        catch (BusinessRuleException ex)
        {
            logger.LogWarning(
                "Business rule violation | CorrelationId={CorrelationId} | Path={Path} | Rule={Rule} | Message={Message}",
                correlationIdProvider.CorrelationId,
                context.Request.Path,
                ex.Rule,
                ex.Message);

            await WriteErrorAsync(context, HttpStatusCode.Conflict,
                ApiResponse.Problem("BUSINESS_RULE_VIOLATION", ex.Message, correlationIdProvider.CorrelationId));
        }
        catch (DomainException ex)
        {
            // Base domain exception — catch after all derived types
            logger.LogWarning(
                "Domain rule violation | CorrelationId={CorrelationId} | Path={Path} | Message={Message}",
                correlationIdProvider.CorrelationId,
                context.Request.Path,
                ex.Message);

            await WriteErrorAsync(context, HttpStatusCode.BadRequest,
                ApiResponse.Problem("DOMAIN_RULE_VIOLATION", ex.Message, correlationIdProvider.CorrelationId));
        }
        catch (SubscriptionEnforcementException ex)
        {
            securityLogger.LogSubscriptionDenial(
                context.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value,
                ex.FeatureKey, context.Request.Path,
                correlationIdProvider.CorrelationId);

            logger.LogWarning(
                "Subscription limit | CorrelationId={CorrelationId} | Path={Path} | Feature={Feature} | Message={Message}",
                correlationIdProvider.CorrelationId,
                context.Request.Path,
                ex.FeatureKey,
                ex.Message);

            await WriteErrorAsync(context, HttpStatusCode.PaymentRequired,
                ApiResponse.Problem("SUBSCRIPTION_LIMIT", ex.Message, correlationIdProvider.CorrelationId));
        }
        catch (InfrastructureException ex)
        {
            logger.LogError(
                ex,
                "Infrastructure failure | CorrelationId={CorrelationId} | Path={Path} | Message={Message}",
                correlationIdProvider.CorrelationId,
                context.Request.Path,
                ex.Message);

            await WriteErrorAsync(context, HttpStatusCode.ServiceUnavailable,
                ApiResponse.Problem("SERVICE_UNAVAILABLE", ex.Message, correlationIdProvider.CorrelationId));
        }
        catch (Exception ex)
        {
            logger.LogError(
                ex,
                "Unhandled exception | CorrelationId={CorrelationId} | Path={Path} | Method={Method} | ExceptionType={ExceptionType}",
                correlationIdProvider.CorrelationId,
                context.Request.Path,
                context.Request.Method,
                ex.GetType().Name);

            await WriteErrorAsync(context, HttpStatusCode.InternalServerError,
                ApiResponse.Problem("INTERNAL_ERROR", "An unexpected error occurred.", correlationIdProvider.CorrelationId));
        }
    }

    private static async Task WriteErrorAsync(HttpContext context, HttpStatusCode statusCode, ApiResponse response)
    {
        if (context.Response.HasStarted)
        {
            return;
        }

        context.Response.Clear();
        context.Response.StatusCode = (int)statusCode;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsync(JsonSerializer.Serialize(response, SerializerOptions));
    }
}
///
