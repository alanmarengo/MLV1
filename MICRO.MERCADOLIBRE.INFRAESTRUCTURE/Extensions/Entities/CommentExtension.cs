using MICRO.MERCADOLIBRE.DOMAIN.Dtos.GetProductById;
using MICRO.MERCADOLIBRE.DOMAIN.Entities;
using static MICRO.MERCADOLIBRE.DOMAIN.Constants.AppConstants.CommentExtensionConstants;

namespace MICRO.MERCADOLIBRE.INFRAESTRUCTURE.Extensions.Entities;

public static class CommentExtension
{
    public static IEnumerable<PublicationCommentDto> MapTopComments(this ICollection<Comment> comments)
    => comments.OrderByDescending(c => c.StarRating ?? 0)
               .Take(TakeValueForPublicationComments)
               .Select(c => new PublicationCommentDto
               {
                   Text = c.Text,
                   Response = c.Response,
                   ItUseful = c.ItUseful,
                   StarRating = c.StarRating,
                   CreatedAt = c.CreatedAt,
                   ImageComments = c.ImageComments.Select(img => img.Url)
               });
}
