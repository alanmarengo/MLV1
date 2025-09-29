using FluentValidation.Results;
using System.Diagnostics.CodeAnalysis;
using static MICRO.MERCADOLIBRE.DOMAIN.Constants.AppConstants.ValidationConstants;

namespace MICRO.MERCADOLIBRE.APPLICATION.Helpers.Validations;

[ExcludeFromCodeCoverage]
public static class ValidatorHelper
{
    public static string MakeErrorMessage(List<ValidationFailure> errors) =>
        string.Join(ErrorMessageSeparator, errors.Select(e => $"{Property}: {e.PropertyName}, {Error}: {e.ErrorMessage}"));

    public static bool IsValidNumber(string value) => double.TryParse(value, out _);
}
