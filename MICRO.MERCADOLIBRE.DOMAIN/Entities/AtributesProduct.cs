namespace MICRO.MERCADOLIBRE.DOMAIN.Entities;

public class AtributesProduct
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public int AtributeId { get; set; }
    public string Value { get; set; }
    public virtual Product Product { get; set; }
    public virtual Atribute Atribute { get; set; }
}
