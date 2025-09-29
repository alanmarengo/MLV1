using System.Diagnostics.CodeAnalysis;
using static MICRO.MERCADOLIBRE.DOMAIN.Constants.AppConstants.SwaggerDocsSpecification;

namespace MICRO.MERCADOLIBRE.PRODUCT.Infraestructure.Extensions.BaseEndpoints;

[ExcludeFromCodeCoverage]
public abstract class AppEndpointBase : EndpointsGroupBase
{
    protected override string SwaggerDocName => DocName;
    protected override string BuildRoutesPrefix(string groupName) =>
        $"api/{groupName}";

}
