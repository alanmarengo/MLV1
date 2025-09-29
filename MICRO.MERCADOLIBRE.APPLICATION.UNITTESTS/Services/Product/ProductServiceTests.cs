using FluentAssertions;
using MICRO.MERCADOLIBRE.APPLICATION.Services;
using MICRO.MERCADOLIBRE.DOMAIN.Dtos.GetProductById;
using MICRO.MERCADOLIBRE.DOMAIN.Interfaces.Repositories;
using NSubstitute;
using Xunit;

namespace MICRO.MERCADOLIBRE.APPLICATION.UNITTESTS.Services.Product;

public class ProductServiceTests
{

    private readonly ProductService _service;
    private readonly IProductRepository _repository = Substitute.For<IProductRepository>();
    private readonly CancellationToken _cancellationToken = CancellationToken.None;

    public ProductServiceTests()
    {
        _service = new ProductService(_repository);
    }

    [Theory]
    [ClassData(typeof(SetupDataTests))]
    public async Task GetProductByIdAsync_ShouldReturnProduct_WhenProductExists(int productId, GetProductByIdResponseDto expected)
    {
        // Arrange
        _repository.GetProductByIdAsync(Arg.Any<int>(), _cancellationToken)
            .Returns(expected);

        // Act
        var actual = await _service.GetProductByIdAsync(productId, CancellationToken.None);

        // Assert
        actual.Should().BeEquivalentTo(expected);

    }
}
