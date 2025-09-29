namespace MICRO.MERCADOLIBRE.DOMAIN.Dtos.GetProductById;

public class ProductMetadataDto
{
    public int PublicationId { get; set; }
    public DateTime PublicationCreatedAt { get; set; }
    public bool PublicationStatus { get; set; }
    public IEnumerable<PublicationCommentDto> Comments { get; set; } = [];
    public IEnumerable<PublicationPaymentMethodDto> PaymentMethods { get; set; } = [];
}
