using FluentAssertions;
using MICRO.MERCADOLIBRE.APPLICATION.FeaturesHandlers.UseCases.Product.GetProductById;
using MICRO.MERCADOLIBRE.DOMAIN.Dtos.GetProductById;
using MICRO.MERCADOLIBRE.DOMAIN.Interfaces.Services;
using NSubstitute;
using Xunit;

namespace MICRO.MERCADOLIBRE.APPLICATION.UNITTESTS.FeaturesHandlers.UseCases.Product.GetProductById;

public class GetProductByIdHandlerTests
{
    private readonly GetProductByIdHandler _handler;
    private readonly IProductService _service = Substitute.For<IProductService>();
    private readonly CancellationToken _cancellationToken = CancellationToken.None;
    public GetProductByIdHandlerTests()
    {
        _handler = new(_service);
    }

    [Theory]
    [ClassData(typeof(SetupDataTests))]
    public async Task HandleAsync_WhenExistsProducts_ReturnProduct(GetProductByIdRequest request, GetProductByIdResponseDto expected)
    {
        //Arrange
        _service.GetProductByIdAsync(Arg.Any<int>(), _cancellationToken)
            .Returns(expected);
        //Act
        var actual = await _handler.Handle(request, _cancellationToken);
        //Assert
        actual.Value.Should().BeEquivalentTo(expected);
    }

    [Fact]
    public async Task HandleAsync_WhenProductIsInvalid_ShouldThrow()
    {
        //Arrange
        var request = new GetProductByIdRequest("invalid-id");
        // Act
        Func<Task> act = async () => await _handler.Handle(request, _cancellationToken);

        // Assert
        await act.Should()
            .ThrowAsync<FormatException>()
            .WithMessage("The input string 'invalid-id' was not in a correct format.");
    }

}
