using MICRO.MERCADOLIBRE.APPLICATION.FeaturesHandlers.UseCases.Product.GetProductById;
using MICRO.MERCADOLIBRE.DOMAIN.Dtos.GetProductById;
using Xunit;

namespace MICRO.MERCADOLIBRE.APPLICATION.UNITTESTS.FeaturesHandlers.UseCases.Product.GetProductById;

public class SetupDataTests : TheoryData<GetProductByIdRequest, GetProductByIdResponseDto>
{
    public SetupDataTests()
    {
        Add(new GetProductByIdRequest("1"), new GetProductByIdResponseDto
        {
            ProductId = 1,
            Name = "Product 1",
            Description = "Description of Product 1",
            Price = 100.00m,
            Stock = 10
        });

        Add(new GetProductByIdRequest("2"), new GetProductByIdResponseDto
        {
            ProductId = 2,
            Name = "Product 2",
            Description = "Description of Product 2",
            Price = 200.00m,
            Stock = 20
        });
    }
}
