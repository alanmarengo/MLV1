using FluentValidation;
using MICRO.MERCADOLIBRE.APPLICATION.FeaturesHandlers.UseCases.Product.GetProductById;
using MICRO.MERCADOLIBRE.DOMAIN.Interfaces.Repositories;
using System.Diagnostics.CodeAnalysis;
using static MICRO.MERCADOLIBRE.APPLICATION.Helpers.Validations.ValidatorHelper;
using static MICRO.MERCADOLIBRE.DOMAIN.Constants.AppConstants.CommonValidationsMessages;

namespace MICRO.MERCADOLIBRE.APPLICATION.Validations.RequestValidations;

[ExcludeFromCodeCoverage]
public class GetProductByIdRequestValidations : AbstractValidator<GetProductByIdRequest>
{
    private readonly IProductRepository _repository;
    public GetProductByIdRequestValidations(IProductRepository repository)
    {
        _repository = repository;

        RuleFor(x => x.ProductId)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(RequiredStringField)
            .Must(IsValidNumber).WithMessage(InvalidValue)
            .MustAsync(async (productId, cancellation) => await _repository.ExistAsync(int.Parse(productId), cancellation))
            .WithMessage(x=> string.Format(ProductDoesNotExist, x.ProductId));
    }
}
