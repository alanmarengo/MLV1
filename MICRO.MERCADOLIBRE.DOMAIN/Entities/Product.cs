namespace MICRO.MERCADOLIBRE.DOMAIN.Entities;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }
    public decimal Height { get; set; }
    public decimal Width { get; set; }
    public decimal Length { get; set; }
    public int Stock { get; set; }
    public int HierarchyTreeId { get; set; }
    public int TradeMarkId { get; set; }
    public virtual TradeMark TradeMark { get; set; }
    public virtual HierarchyTree HierarchyTree { get; set; }
    public virtual Publication Publication { get; set; }
    public virtual ICollection<ImageProduct> ImageProducts { get; set; }
    public virtual ICollection<AtributesProduct> AtributesProduct { get; set; }
}
