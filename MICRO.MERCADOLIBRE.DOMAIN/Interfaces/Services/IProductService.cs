using MICRO.MERCADOLIBRE.DOMAIN.Dtos.GetProductById;

namespace MICRO.MERCADOLIBRE.DOMAIN.Interfaces.Services;

public interface IProductService
{
    Task<GetProductByIdResponseDto> GetProductByIdAsync(int productId, CancellationToken cancellationToken);
}
