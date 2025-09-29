using FluentValidation;
using MICRO.MERCADOLIBRE.APPLICATION.Services;
using MICRO.MERCADOLIBRE.BOOTSTRAP.Behaviors;
using MICRO.MERCADOLIBRE.DOMAIN.Interfaces.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using static MICRO.MERCADOLIBRE.DOMAIN.Constants.AppConstants.AssembliesConstants;

namespace MICRO.MERCADOLIBRE.BOOTSTRAP.Providers;

[ExcludeFromCodeCoverage]
public static  class ApplicationConfiguration
{
    public static void ConfigureApplicationServices(this IServiceCollection services)
    {
        services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());    
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(Assembly.Load(Application));
            cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });
        services.AddValidatorsFromAssemblies(AppDomain.CurrentDomain.GetAssemblies());
        services.AddTransient<IProductService, ProductService>();
    }
}
