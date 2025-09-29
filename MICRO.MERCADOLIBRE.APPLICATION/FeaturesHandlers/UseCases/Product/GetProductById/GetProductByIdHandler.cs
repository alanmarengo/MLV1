using FluentResults;
using MediatR;
using MICRO.MERCADOLIBRE.DOMAIN.Dtos.GetProductById;
using MICRO.MERCADOLIBRE.DOMAIN.Interfaces.Services;

namespace MICRO.MERCADOLIBRE.APPLICATION.FeaturesHandlers.UseCases.Product.GetProductById;

public class GetProductByIdHandler(IProductService _service) : IRequestHandler<GetProductByIdRequest, Result<GetProductByIdResponseDto>>
{
    public async Task<Result<GetProductByIdResponseDto>> Handle(GetProductByIdRequest request, CancellationToken cancellationToken)
        => await _service.GetProductByIdAsync(int.Parse(request.ProductId), cancellationToken);

}
