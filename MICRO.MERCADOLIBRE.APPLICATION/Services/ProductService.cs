using MICRO.MERCADOLIBRE.DOMAIN.Dtos.GetProductById;
using MICRO.MERCADOLIBRE.DOMAIN.Interfaces.Repositories;
using MICRO.MERCADOLIBRE.DOMAIN.Interfaces.Services;

namespace MICRO.MERCADOLIBRE.APPLICATION.Services;

public class ProductService(IProductRepository _repository) : IProductService
{
    public async Task<GetProductByIdResponseDto> GetProductByIdAsync(int productId, CancellationToken cancellationToken)
        => await _repository.GetProductByIdAsync(productId, cancellationToken);
}
