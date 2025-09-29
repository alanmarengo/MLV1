using MICRO.MERCADOLIBRE.DOMAIN.Dtos.GetProductById;

namespace MICRO.MERCADOLIBRE.DOMAIN.Interfaces.Repositories;

public interface IProductRepository
{
    Task<bool> ExistAsync(int productId, CancellationToken cancellationToken);
    Task<GetProductByIdResponseDto> GetProductByIdAsync(int productId, CancellationToken cancellationToken);
}
