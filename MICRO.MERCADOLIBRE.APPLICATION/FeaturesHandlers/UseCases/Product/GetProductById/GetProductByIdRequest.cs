using FluentResults;
using MediatR;
using MICRO.MERCADOLIBRE.DOMAIN.Dtos.GetProductById;

namespace MICRO.MERCADOLIBRE.APPLICATION.FeaturesHandlers.UseCases.Product.GetProductById;

public record GetProductByIdRequest(string ProductId) : IRequest<Result<GetProductByIdResponseDto>>;

