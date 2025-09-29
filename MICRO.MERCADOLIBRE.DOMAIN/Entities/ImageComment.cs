namespace MICRO.MERCADOLIBRE.DOMAIN.Entities;

public class ImageComment
{
    public int Id { get; set; }
    public int CommentId { get; set; }
    public string Url { get; set; }
    public Comment Comment { get; set; }
}
