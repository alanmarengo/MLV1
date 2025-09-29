using FluentResults;
using System.Diagnostics.CodeAnalysis;
using static MICRO.MERCADOLIBRE.DOMAIN.Constants.AppConstants.HTTPConstants;

namespace MICRO.MERCADOLIBRE.PRODUCT.Infraestructure.Extensions;

[ExcludeFromCodeCoverage]
public static class ResultExtensions
{
    private static readonly Dictionary<string, Func<object?, IResult>> TypedResultsDic = new()
{
    { HttpMethods.Get, value => value != null ? TypedResults.Ok(value) : TypedResults.NoContent() },
    { HttpMethods.Post, value => TypedResults.Created(HttpPostTypeResultDescription, value) },
    { HttpMethods.Put, value => TypedResults.Created(HttpPutTypeResultDescription, value) },
    { HttpMethods.Delete, value => TypedResults.Accepted(string.Empty, value) },
};

    //TODO : Delete problem cases
    public static IResult ToHttpResult<T>(this Result<T> result, HttpContext context)
    {
        if (result.IsFailed)
        {
            return result.Error() is not ExceptionalError
                ? TypedResults.BadRequest(result.Error().Metadata)
                : TypedResults.Problem(
                    detail: result.Error().Message,
                    statusCode: InternalServerErrorStatusCode,
                    title: InternalServerErrorMessage);
        }

        return TypedResultsDic[context.Request.Method](result.Value);
    }

    public static IError Error(this ResultBase result) => result.Errors[0];
}
