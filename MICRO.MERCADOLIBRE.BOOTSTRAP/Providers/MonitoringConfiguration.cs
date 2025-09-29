using MICRO.MERCADOLIBRE.INFRAESTRUCTURE.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using System.Diagnostics.CodeAnalysis;
using static MICRO.MERCADOLIBRE.DOMAIN.Constants.AppConstants.HealthCheckConstants;

namespace MICRO.MERCADOLIBRE.BOOTSTRAP.Providers;

[ExcludeFromCodeCoverage]
public static class MonitoringConfiguration
{
    public static IServiceCollection AddAppHealthChecks(this IServiceCollection services)
    {
        services.AddHealthChecks()
            .AddCheck(CheckMemory, () =>
            {
                using var scope = services.BuildServiceProvider().CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<ApplicationMemoryContext>();
                return db.Database.IsInMemory()
                    ? HealthCheckResult.Healthy(CheckMemoryHealthy)
                    : HealthCheckResult.Unhealthy(CheckMemoryUnhealthy);
            })
            .AddCheck(CheckMemoryUsage, () =>
            {
                long memoryUsed = GC.GetTotalMemory(false);
                return memoryUsed < MaxMemoryInUseHealthy
                    ? HealthCheckResult.Healthy(string.Format(CheckMemoryUsageHealthy, memoryUsed / 1024 / 1024 ))
                    : HealthCheckResult.Degraded(string.Format(CheckMemoryUsageDegraded, memoryUsed / 1024 / 1024));
            });
        return services;
    }
}
