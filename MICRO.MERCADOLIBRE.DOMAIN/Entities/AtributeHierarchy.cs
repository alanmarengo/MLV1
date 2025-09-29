namespace MICRO.MERCADOLIBRE.DOMAIN.Entities;

public class AtributeHierarchy
{
    public int Id { get; set; }
    public int HierarchyId { get; set; }
    public int AtributesId { get; set; }
    public virtual ICollection<Atribute> Atributes { get; set; }
    public virtual ICollection<HierarchyTree> HierarchyTrees { get; set; }
}
