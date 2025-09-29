using MICRO.MERCADOLIBRE.APPLICATION.FeaturesHandlers.UseCases.Product.GetProductById;
using MICRO.MERCADOLIBRE.DOMAIN.Dtos.GetProductById;
using Xunit;

namespace MICRO.MERCADOLIBRE.APPLICATION.UNITTESTS.Services.Product;

public class SetupDataTests : TheoryData<int, GetProductByIdResponseDto>
{
    public SetupDataTests()
    {
        Add(1, new GetProductByIdResponseDto
        {
            ProductId = 1,
            Name = "Product 1",
            Description = "Description of Product 1",
            Price = 100.00m,
            Stock = 10
        });

        Add(2, new GetProductByIdResponseDto
        {
            ProductId = 2,
            Name = "Product 2",
            Description = "Description of Product 2",
            Price = 200.00m,
            Stock = 20
        });
        Add(50, null);
    }
}