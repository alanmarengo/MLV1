using MICRO.MERCADOLIBRE.DOMAIN.Dtos.GetProductById;
using MICRO.MERCADOLIBRE.DOMAIN.Interfaces.Repositories;
using MICRO.MERCADOLIBRE.INFRAESTRUCTURE.Context;
using MICRO.MERCADOLIBRE.INFRAESTRUCTURE.Extensions.Entities;
using Microsoft.EntityFrameworkCore;

namespace MICRO.MERCADOLIBRE.INFRAESTRUCTURE.Repositories;

public class ProductRepository(ApplicationMemoryContext _context) : IProductRepository
{
    public async Task<bool> ExistAsync(int productId, CancellationToken cancellationToken)
        => await _context.Products.AnyAsync(x => x.Id == productId, cancellationToken);

    public async Task<GetProductByIdResponseDto> GetProductByIdAsync(int productId, CancellationToken cancellationToken)
    {
        var product = await _context.Products
                            .AddNecessaryIncludesAndNavigators()
                            .FirstOrDefaultAsync(p => p.Id == productId, cancellationToken);

        return product.MapToGetProductByIdResponse(_context.Products);
    }
}
