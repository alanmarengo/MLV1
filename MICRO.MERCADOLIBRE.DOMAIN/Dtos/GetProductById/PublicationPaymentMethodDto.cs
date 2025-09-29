namespace MICRO.MERCADOLIBRE.DOMAIN.Dtos.GetProductById;

public class PublicationPaymentMethodDto
{
    public string Name { get; set; } = string.Empty;
    public string Logo { get; set; } = string.Empty;
    public int? Installments { get; set; }
    public decimal? InstallmentRate { get; set; }
}
