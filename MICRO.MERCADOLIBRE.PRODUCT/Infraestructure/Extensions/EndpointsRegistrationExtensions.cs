using MICRO.MERCADOLIBRE.PRODUCT.Infraestructure.Extensions.BaseEndpoints;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using static MICRO.MERCADOLIBRE.DOMAIN.Constants.AppConstants.HTTPConstants;
using static MICRO.MERCADOLIBRE.DOMAIN.Constants.AppConstants.HealthCheckConstants;

namespace MICRO.MERCADOLIBRE.PRODUCT.Infraestructure.Extensions;

[ExcludeFromCodeCoverage]
public static class EndpointsRegistrationExtensions
{
    public static void MapEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapMainHealthCheck();
        var endpoints = DiscoverEndpoints();
        endpoints.ForEach(x => x.MapEndpoints(app));
    }

    private static List<EndpointsGroupBase> DiscoverEndpoints()
        => [.. typeof(EndpointsGroupBase).Assembly
                .GetTypes()
                .Where(p => p is { IsClass: true, IsAbstract: false } && p.IsAssignableTo(typeof(EndpointsGroupBase)))
                .Select(Activator.CreateInstance)
                .Cast<EndpointsGroupBase>()];

    private static void MapMainHealthCheck(this IEndpointRouteBuilder app)
        => app.MapHealthChecks(Patern, new HealthCheckOptions
            {
                ResponseWriter = async (context, report) =>
                {
                    context.Response.ContentType = ContentTypeJson;
                    var result = new
                    {
                        status = report.Status.ToString(),
                        checks = report.Entries.Select(e => new
                        {
                            name = e.Key,
                            status = e.Value.Status.ToString(),
                            description = e.Value.Description
                        }),
                        totalDuration = report.TotalDuration.TotalMilliseconds
                    };
                    await context.Response.WriteAsync(JsonSerializer.Serialize(result));
                }
            });
}
