namespace MICRO.MERCADOLIBRE.DOMAIN.Dtos.GetProductById;

public class PublicationCommentDto
{
    public string Text { get; set; } = string.Empty;
    public string? Response { get; set; } = string.Empty;
    public int? ItUseful { get; set; }
    public int? StarRating { get; set; }
    public DateTime CreatedAt { get; set; }
    public IEnumerable<string> ImageComments { get; set; } = [];
}
