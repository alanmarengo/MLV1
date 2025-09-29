using FluentResults;
using FluentValidation;
using MediatR;
using MICRO.MERCADOLIBRE.APPLICATION.Helpers.Validations;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using static MICRO.MERCADOLIBRE.DOMAIN.Constants.AppConstants.ValidationConstants;

namespace MICRO.MERCADOLIBRE.BOOTSTRAP.Behaviors;

[ExcludeFromCodeCoverage]
public class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> _validators)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    public async Task<TResponse> Handle(
     TRequest request,
     RequestHandlerDelegate<TResponse> next,
     CancellationToken cancellationToken)
    {
        var context = new ValidationContext<TRequest>(request);

        var validationFailures = await Task.WhenAll(
            _validators.Select(validator => validator.ValidateAsync(context, cancellationToken)));

        var errors = validationFailures
            .Where(validationResult => !validationResult.IsValid)
            .Select(validationResult => ValidatorHelper.MakeErrorMessage(validationResult.Errors))
            .Select(errorMessages => new Error(Message).WithMetadata(MetadataName, errorMessages))
            .ToList();

        if (errors.Any())
        {
            return (TResponse)(typeof(TResponse).IsGenericType ? GetRequestGenericTypeAsObject(errors) : GetRequestTypeAsObject(errors));
        }

        return await next();
    }

    private static object? GetRequestTypeAsObject(IEnumerable<Error> errors)
    {
        var failMethodNonGeneric = typeof(Result)
            .GetMethods(BindingFlags.Public | BindingFlags.Static)
            .FirstOrDefault(m => m.Name == nameof(Result.Fail)
                                 && m.GetParameters().Length == 1
                                 && m.GetParameters()[0].ParameterType == typeof(IEnumerable<IError>));

        return failMethodNonGeneric == null
            ? throw new InvalidOperationException(InvalidOperationExceptionMessage)
            : failMethodNonGeneric.Invoke(null, [errors]);
    }

    private static object? GetRequestGenericTypeAsObject(IEnumerable<Error> errors)
    {
        var genericArgument = typeof(TResponse).GetGenericArguments()[0];

        var failMethod = typeof(Result)
            .GetMethods(BindingFlags.Public | BindingFlags.Static)
            .FirstOrDefault(m => m.Name == nameof(Result.Fail)
                                 && m.IsGenericMethod
                                 && m.GetParameters().Length == 1
                                 && m.GetParameters()[0].ParameterType == typeof(IEnumerable<IError>))
            ?? throw new InvalidOperationException(InvalidOperationExceptionMessage);
        var genericFailMethod = failMethod.MakeGenericMethod(genericArgument);
        return genericFailMethod.Invoke(null, [errors]);
    }
}
