using MICRO.MERCADOLIBRE.DOMAIN.Entities;

namespace MICRO.MERCADOLIBRE.INFRAESTRUCTURE.Extensions.Entities;

public static class AtributesProductExtension
{
    public static Dictionary<string, string> MapAtributes(this ICollection<AtributesProduct> attributes)
    => attributes.ToDictionary(a => a.Atribute.Description, a => a.Value);
}
