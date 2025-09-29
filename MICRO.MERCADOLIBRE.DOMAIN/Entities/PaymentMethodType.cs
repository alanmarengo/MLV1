namespace MICRO.MERCADOLIBRE.DOMAIN.Entities;

public class PaymentMethodType
{
    public int Id { get; set; }
    public string Description { get; set; } 
    public string Logo { get; set; } 
    public virtual ICollection<PaymentMethod> PaymentMethods { get; set; } 
}
