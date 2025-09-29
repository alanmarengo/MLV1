namespace MICRO.MERCADOLIBRE.DOMAIN.Entities;

public class PaymentMethodConfiguration
{
    public int Id { get; set; }
    public int PaymentMethodId { get; set; }
    public int? Installments { get; set; }
    public decimal? InstallmentRate { get; set; }
    public virtual PaymentMethod PaymentMethods { get; set; } 
}
