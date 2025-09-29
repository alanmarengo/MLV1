using MICRO.MERCADOLIBRE.DOMAIN.Entities;

namespace MICRO.MERCADOLIBRE.INFRAESTRUCTURE.Extensions.Entities;

public static class ImageProductExtension
{
    public static IEnumerable<string> MapImages(this ICollection<ImageProduct> images)
      => images.Select(i => i.Url);


    public static string MapImageFromRelationalProduct(this ICollection<ImageProduct> images)
        => images.Select(i => i.Url).FirstOrDefault() ?? string.Empty;
}
