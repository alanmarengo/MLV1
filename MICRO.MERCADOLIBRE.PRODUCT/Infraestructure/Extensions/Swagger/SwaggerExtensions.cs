using Microsoft.OpenApi.Models;
using System.Diagnostics.CodeAnalysis;
using static MICRO.MERCADOLIBRE.DOMAIN.Constants.AppConstants.SwaggerDocsSpecification;

namespace MICRO.MERCADOLIBRE.PRODUCT.Infraestructure.Extensions.Swagger;

[ExcludeFromCodeCoverage]
public static class SwaggerExtensions
{
    public static void AddSwaggerApiExplorer(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc(DocName, new OpenApiInfo
            {
                Title = DocName,
                Version = ApiVersion,
                Description = Description
            });
        });
    }
    public static void UseSwaggerApiExplorer(this IApplicationBuilder app)
    {
        app.UseSwagger();
        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint(SwaggerEndpoint, SwaggerEndpointName);
            options.RoutePrefix = RoutePrefix;
        });
    }
}

