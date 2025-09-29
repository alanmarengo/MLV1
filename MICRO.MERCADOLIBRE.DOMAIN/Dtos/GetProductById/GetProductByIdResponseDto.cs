namespace MICRO.MERCADOLIBRE.DOMAIN.Dtos.GetProductById;

public class GetProductByIdResponseDto
{
    public int ProductId { get; set; }
    public decimal Price { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Height { get; set; }
    public decimal Width { get; set; }
    public decimal Length { get; set; }
    public int Stock { get; set; }
    public int HierarchyTreeId { get; set; }
    public string TradeMarkDescription { get; set; } = string.Empty;
    public int TradeMarkId { get; set; } 
    public IEnumerable<string> ImageProducts { get; set; } = [];
    public Dictionary<string, string> AtributesProduct { get; set; } = [];
    public ProductMetadataDto ProductMetadata { get; set; } = new();
    public IEnumerable<ProductDto> RelatedProductsByTradeMark { get; set; } = [];
    public IEnumerable<ProductDto> RelatedProductsBySeller { get; set; } = [];
    public IEnumerable<ProductDto> RelatedProductsByHierarchy{ get; set; } = [];

}
