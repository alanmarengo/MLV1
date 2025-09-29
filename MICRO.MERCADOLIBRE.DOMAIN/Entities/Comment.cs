namespace MICRO.MERCADOLIBRE.DOMAIN.Entities;

public class Comment
{
    public int Id { get; set; }
    public int PublicationId { get; set; }
    public int UserId { get; set; }
    public string Text { get; set; } 
    public string? Response { get; set; } 
    public int? ItUseful { get; set; }
    public int? StarRating { get; set; }
    public DateTime CreatedAt { get; set; }
    public virtual Publication Publication { get; set; } 
    public virtual ICollection<ImageComment> ImageComments { get; set; } 
}
