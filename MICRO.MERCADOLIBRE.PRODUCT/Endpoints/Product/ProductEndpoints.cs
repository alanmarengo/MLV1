using MediatR;
using MICRO.MERCADOLIBRE.APPLICATION.FeaturesHandlers.UseCases.Product.GetProductById;
using MICRO.MERCADOLIBRE.PRODUCT.Infraestructure.Extensions;
using MICRO.MERCADOLIBRE.PRODUCT.Infraestructure.Extensions.BaseEndpoints;
using MICRO.MERCADOLIBRE.PRODUCT.Infraestructure.Extensions.RateLimit;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics.CodeAnalysis;
using static MICRO.MERCADOLIBRE.DOMAIN.Constants.AppConstants.EndpointsGroupName;
using static MICRO.MERCADOLIBRE.DOMAIN.Constants.AppConstants.EndpointsRoutes;

namespace MICRO.MERCADOLIBRE.PRODUCT.Endpoints.Product;

[ExcludeFromCodeCoverage]
public class ProductEndpoints : AppEndpointBase
{
    protected override string GroupName => ProductGroupName;

    protected override void MapEndpointsGroup(RouteGroupBuilder endpointsGroup)
    {
        endpointsGroup.MapGet(GetProductById, async (
          [FromQuery] string productId,
          HttpContext context,
          IMediator _mediator,
          CancellationToken ct) =>
        {
            var request = new GetProductByIdRequest(productId);
            var result = await _mediator.Send(request, ct);
            return result.ToHttpResult(context);
        })
         .Produces(StatusCodes.Status200OK)
         .Produces(StatusCodes.Status404NotFound)
         .WithName(GetProductById)
         .WithTags(GroupName)
         .WithGetProductRateLimit();

    }
}
