using System.Threading.RateLimiting;
using static MICRO.MERCADOLIBRE.DOMAIN.Constants.AppConstants.RateLimitConstants;

namespace MICRO.MERCADOLIBRE.PRODUCT.Infraestructure.Extensions.RateLimit;

public static class RateLimitExtensions
{
    public static IServiceCollection AddAppRateLimiting(this IServiceCollection services)
    {
        services.AddRateLimiter(options =>
        {
            options.AddPolicy(Policy, context =>
              RateLimitPartition.GetFixedWindowLimiter(
                  partitionKey: context.Connection.RemoteIpAddress?.ToString() ?? PartitionKey,
                  factory: _ => new FixedWindowRateLimiterOptions
                  {
                      PermitLimit = 5,
                      Window = TimeSpan.FromSeconds(10),
                      QueueLimit = 0,
                      QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                      AutoReplenishment = true
                  }))
              .OnRejected = async (context, ct) =>
              {
                  context.HttpContext.Response.StatusCode = ToManyRequestHTTPCode;
                  await context.HttpContext.Response.WriteAsync(ResponseMessage, ct);
              };
        });

        return services;
    }

    public static IEndpointConventionBuilder WithGetProductRateLimit(this IEndpointConventionBuilder builder)
    {
        return builder.RequireRateLimiting(Policy);
    }
}
