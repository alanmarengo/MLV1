using MICRO.MERCADOLIBRE.DOMAIN.Dtos.GetProductById;
using MICRO.MERCADOLIBRE.DOMAIN.Entities;

namespace MICRO.MERCADOLIBRE.INFRAESTRUCTURE.Extensions.Entities;

public static class PaymentMethodExtension
{
    public static IEnumerable<PublicationPaymentMethodDto> MapPaymentMethods(this ICollection<PaymentMethod> methods)
       => methods.Select(pm => new PublicationPaymentMethodDto
       {
           Name = pm.PaymentMethodType.Description,
           Logo = pm.PaymentMethodType.Logo,
           Installments = pm.PaymentMethodConfiguration.FirstOrDefault()?.Installments,
           InstallmentRate = pm.PaymentMethodConfiguration.FirstOrDefault()?.InstallmentRate
       });
}
