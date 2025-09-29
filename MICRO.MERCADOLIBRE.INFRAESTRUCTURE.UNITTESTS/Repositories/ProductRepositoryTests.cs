using FluentAssertions;
using MICRO.MERCADOLIBRE.INFRAESTRUCTURE.Context;
using MICRO.MERCADOLIBRE.INFRAESTRUCTURE.Repositories;
using MICRO.MERCADOLIBRE.INFRAESTRUCTURE.UNITTESTS.Context.Fixtures;
using Xunit;
using static MICRO.MERCADOLIBRE.INFRAESTRUCTURE.UNITTESTS.Helpers.ProductRepositoryTestsHelper;

namespace MICRO.MERCADOLIBRE.INFRAESTRUCTURE.UNITTESTS.Repositories;

public class ProductRepositoryTests : IClassFixture<ProductFixture>
{
    private readonly ProductRepository _repository;
    private readonly ApplicationMemoryContext _context;
    private readonly CancellationToken _cancellationToken = CancellationToken.None;

    public ProductRepositoryTests(ProductFixture fixture) 
    {
        _context = fixture.Context;
        _repository = new ProductRepository(_context);
    }

    [Fact]
    public async Task GetProductByIdAsync_WhenDataExists_ReturnsProductDto()
    {
        //Arrange
        var expected = GetExpectedProduct();
        var productId = 1;
        // Act
        var actual = await _repository.GetProductByIdAsync(productId, _cancellationToken);
        // Assert
        actual.Should().BeEquivalentTo(expected, options => options
             .Excluding(ctx => ctx.Path.Contains("CreatedAt")));
    }


    [Theory]
    [ClassData(typeof(SetupDataTests))]
    public async Task ExistAsync_ShouldReturn_ReturnsExpected(int productId, bool expected)
    {
        // Act
        var actual = await _repository.ExistAsync(productId, _cancellationToken);
        // Assert
        actual.Should().Be(expected);
    }
}
