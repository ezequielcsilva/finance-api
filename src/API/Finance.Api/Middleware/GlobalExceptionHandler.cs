using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Finance.Api.Middleware;

internal sealed class GlobalExceptionHandler(
    ILogger<GlobalExceptionHandler> logger,
    IHostEnvironment env)
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        (int statusCode, string type, string title) = exception switch
        {
            ArgumentNullException => (StatusCodes.Status400BadRequest, "https://datatracker.ietf.org/doc/html/rfc7231#section-6.5.1", "Bad request"),
            ArgumentException => (StatusCodes.Status400BadRequest, "https://datatracker.ietf.org/doc/html/rfc7231#section-6.5.1", "Bad request"),
            InvalidOperationException { Message: var msg } when msg.Contains("Pocket", StringComparison.OrdinalIgnoreCase) => (StatusCodes.Status400BadRequest, "https://datatracker.ietf.org/doc/html/rfc7231#section-6.5.1", "Bad request"),
            _ => (StatusCodes.Status500InternalServerError, "https://datatracker.ietf.org/doc/html/rfc7231#section-6.6.1", "Server failure")
        };

        if (statusCode >= 500)
        {
            logger.LogError(exception, "Unhandled exception occurred");
        }
        else if (logger.IsEnabled(LogLevel.Debug))
        {
            logger.LogDebug(exception, "Client error: {Message}", exception.Message);
        }

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Type = type,
            Title = title,
            Detail = env.IsDevelopment() || env.EnvironmentName == "IntegrationTest" ? exception.Message : null
        };

        if (env.IsDevelopment() || env.EnvironmentName == "IntegrationTest")
        {
            problemDetails.Extensions["exception"] = exception.GetType().Name;
            if (exception.InnerException is { } inner)
            {
                problemDetails.Extensions["innerException"] = inner.Message;
            }
        }

        httpContext.Response.StatusCode = statusCode;

        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

        return true;
    }
}
