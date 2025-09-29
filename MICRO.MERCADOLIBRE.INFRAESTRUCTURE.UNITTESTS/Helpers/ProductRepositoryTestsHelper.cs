using MICRO.MERCADOLIBRE.DOMAIN.Dtos.GetProductById;
using MICRO.MERCADOLIBRE.DOMAIN.Dtos;

namespace MICRO.MERCADOLIBRE.INFRAESTRUCTURE.UNITTESTS.Helpers;

public static class ProductRepositoryTestsHelper
{
    public static GetProductByIdResponseDto GetExpectedProduct()
        => new()
                {
                    ProductId = 1,
                    Price = 100,
                    Name = "Producto Principal",
                    Description = "Producto principal con muchas relaciones",
                    Height = 0,
                    Width = 0,
                    Length = 0,
                    Stock = 10,
                    HierarchyTreeId = 1,
                    TradeMarkDescription = "Marca A",
                    TradeMarkId = 1,
                    ImageProducts = new List<string>
                         {
                            "img1.jpg",
                            "img2.jpg"
                         },
                    AtributesProduct = new Dictionary<string, string>
                        {
                            { "Color", "Rojo" },
                            { "Tamaño", "Grande" }
                        },
                    ProductMetadata = new ProductMetadataDto
                    {
                        PublicationId = 1,
                        PublicationCreatedAt = DateTime.Parse("2025-08-22T21:09:04.6224825-03:00"),
                        PublicationStatus = true,
                        Comments = new List<PublicationCommentDto>
                            {
                            new() {
                                Text = "Excelente",
                                Response = null,
                                ItUseful = null,
                                StarRating = 5,
                                CreatedAt = DateTime.Parse("2025-08-23T21:09:04.6244313-03:00"),
                                ImageComments = new List<string> { "imgcomment1.jpg" }
                            },
                            new()
                            {
                                Text = "Bueno",
                                Response = null,
                                ItUseful = null,
                                StarRating = 4,
                                CreatedAt = DateTime.Parse("2025-08-23T21:09:04.6244957-03:00"),
                                ImageComments = new List<string>()
                            }
                            },
                        PaymentMethods = new List<PublicationPaymentMethodDto>
                        {
                            new()
                            {
                                Name = "Tarjeta",
                                Logo = "logo1.png",
                                Installments = 3,
                                InstallmentRate = 1.5m
                            },
                            new()
                            {
                                Name = "Efectivo",
                                Logo = "logo2.png",
                                Installments = null,
                                InstallmentRate = null
                            }
                        }
                    }
                };
}

