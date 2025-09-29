using MICRO.MERCADOLIBRE.DOMAIN.Interfaces.Repositories;
using MICRO.MERCADOLIBRE.INFRAESTRUCTURE.Context;
using MICRO.MERCADOLIBRE.INFRAESTRUCTURE.Context.InMemoryData;
using MICRO.MERCADOLIBRE.INFRAESTRUCTURE.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Diagnostics.CodeAnalysis;
using static MICRO.MERCADOLIBRE.DOMAIN.Constants.AppConstants.EFCOREConstants;

namespace MICRO.MERCADOLIBRE.BOOTSTRAP.Providers;

[ExcludeFromCodeCoverage]
public static class PersistenceConfiguration
{
    public static void ConfigurePersistenceServices(this IServiceCollection services)
    {
        services.AddDbContext<ApplicationMemoryContext>(options =>
             options.UseInMemoryDatabase(InMemoryDataBaseName));
        services.AddTransient<IProductRepository, ProductRepository>();

        var sp = services.BuildServiceProvider();
        var context = sp.GetRequiredService<ApplicationMemoryContext>();
        InMemoryDataSeeder.Seed(context);
    }
}
