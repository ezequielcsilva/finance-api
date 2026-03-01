using System.Reflection;
using Finance.Common.Domain;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Finance.Common.Application.Behaviors;

public sealed class ExceptionHandlingBehavior<TRequest, TResponse>(
    ILogger<ExceptionHandlingBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
    where TResponse : Result
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        try
        {
            return await next();
        }
        catch (Exception ex)
        {
            Error error = ex switch
            {
                ArgumentNullException => Error.Validation("BadRequest", ex.Message),
                ArgumentException => Error.Validation("BadRequest", ex.Message),
                _ => Error.Failure("Unhandled.Error", ex.Message)
            };

            if (error.Type == ErrorType.Failure)
            {
                logger.LogError(ex, "Unhandled exception for {RequestName}", typeof(TRequest).Name);
            }

            return CreateFailureResult(error);
        }
    }

    private static TResponse CreateFailureResult(Error error)
    {
        Type responseType = typeof(TResponse);
        if (responseType.IsGenericType && responseType.GetGenericTypeDefinition() == typeof(Result<>))
        {
            Type valueType = responseType.GetGenericArguments()[0];
            MethodInfo? method = Array.Find(
                typeof(Result).GetMethods(BindingFlags.Public | BindingFlags.Static),
                m => m.Name == "Failure" && m.IsGenericMethod && m.GetParameters().Length == 1);
            if (method is not null)
            {
                return (TResponse)method.MakeGenericMethod(valueType).Invoke(null, [error])!;
            }
        }

        return (TResponse)(object)Result.Failure(error);
    }
}
