using MICRO.MERCADOLIBRE.BOOTSTRAP.Middlewares;
using MICRO.MERCADOLIBRE.BOOTSTRAP.Providers;
using MICRO.MERCADOLIBRE.PRODUCT.Infraestructure.Extensions.RateLimit;
using MICRO.MERCADOLIBRE.PRODUCT.Infraestructure.Extensions.Swagger;
using System.Diagnostics.CodeAnalysis;

namespace MICRO.MERCADOLIBRE.PRODUCT.Infraestructure.Extensions;

[ExcludeFromCodeCoverage]
public static class ProgramExtensions
{
    public static void ConfigureWebApplicationBuilder(this WebApplicationBuilder builder)
    {
        builder.Services.Configure<RouteHandlerOptions>(options =>
        {
            options.ThrowOnBadRequest = true;
        });
        builder.Services.AddSwaggerApiExplorer();
        builder.Services.ConfigurePersistenceServices();
        builder.Services.ConfigureApplicationServices();
        builder.Services.AddAppHealthChecks();
        builder.Services.AddAppRateLimiting();
    }

    public static void ConfigureWebApplication(this WebApplication app)
    {
        if (app.Environment.IsDevelopment() || app.Environment.IsProduction())
        {
            app.UseSwaggerApiExplorer();
        }
        app.UseMiddleware<ExceptionMiddleware>();
        app.UseHttpsRedirection();
        app.MapEndpoints();
        app.UseRateLimiter();
    }
}
