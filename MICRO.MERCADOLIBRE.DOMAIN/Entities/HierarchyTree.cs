
namespace MICRO.MERCADOLIBRE.DOMAIN.Entities;

public class HierarchyTree
{
    public int Id { get; set; }
    public string Description { get; set; }
    public int? ParentId { get; set; }
    public virtual ICollection<Product> Products { get; set; }
}
