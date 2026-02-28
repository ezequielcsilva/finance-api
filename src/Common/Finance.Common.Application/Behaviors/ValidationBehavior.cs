using System.Reflection;
using Finance.Common.Domain;
using FluentValidation;
using MediatR;

namespace Finance.Common.Application.Behaviors;

public sealed class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
    where TResponse : Result
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (!_validators.Any())
        {
            return await next().ConfigureAwait(false);
        }

        ValidationContext<TRequest> context = new(request);
        FluentValidation.Results.ValidationResult[] validationResults =
            await Task.WhenAll(_validators.Select(v => v.ValidateAsync(context, cancellationToken))).ConfigureAwait(false);

        var failures = validationResults
            .SelectMany(r => r.Errors)
            .Where(f => f is not null)
            .ToList();

        if (failures.Count != 0)
        {
            var error = Error.Validation(
                "Validation.Error",
                string.Join("; ", failures.Select(f => f.ErrorMessage)));
            return CreateFailureResult(error);
        }

        return await next().ConfigureAwait(false);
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
