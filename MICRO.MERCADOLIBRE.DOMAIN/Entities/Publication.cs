namespace MICRO.MERCADOLIBRE.DOMAIN.Entities;

public class Publication
{
    public int Id { get; set; }
    public string Title { get; set; }
    public DateTime CreateAt { get; set; }
    public bool IsActive { get; set; }
    public int OwnerId { get; set; }
    public int productId { get; set; }
    public virtual Product Product { get; set; }
    public virtual ICollection<Comment> Comments { get; set; }
    public virtual ICollection<PaymentMethod> PaymentMethods { get; set; }
}
