namespace MICRO.MERCADOLIBRE.DOMAIN.Entities;

public class PaymentMethod
{
    public int Id { get; set; }
    public int PaymentTypeId { get; set; }
    public bool IsActive { get; set; }
    public int PublicationId { get; set; }
    public virtual Publication Publication { get; set; } 
    public virtual PaymentMethodType PaymentMethodType { get; set; } 
    public virtual ICollection<PaymentMethodConfiguration> PaymentMethodConfiguration { get; set; }
}
