using Microsoft.AspNetCore.Http;
using System.Diagnostics.CodeAnalysis;
using System.Net.Mime;
using System.Text.Json;
using static MICRO.MERCADOLIBRE.DOMAIN.Constants.AppConstants.ExceptionMiddlewareMessages;

namespace MICRO.MERCADOLIBRE.BOOTSTRAP.Middlewares;


[ExcludeFromCodeCoverage]
public class ExceptionMiddleware(
    RequestDelegate _next)
{
    private readonly JsonSerializerOptions _jsonOptions = new() { WriteIndented = true };

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex.Message, context.RequestAborted);
        }
    }

    private Task HandleExceptionAsync(HttpContext context, string message, CancellationToken ct)
    {
        context.Response.ContentType = MediaTypeNames.Application.Json;
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        return context.Response.WriteAsync(JsonSerializer.Serialize(new
        {
            success = false,
            message = string.Format(InternalError, message),
        }, _jsonOptions), ct);
    }
}
