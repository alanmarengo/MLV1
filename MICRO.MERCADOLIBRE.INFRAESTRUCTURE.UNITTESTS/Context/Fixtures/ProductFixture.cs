using MICRO.MERCADOLIBRE.DOMAIN.Entities;
using MICRO.MERCADOLIBRE.INFRAESTRUCTURE.UNITTESTS.Helpers;

namespace MICRO.MERCADOLIBRE.INFRAESTRUCTURE.UNITTESTS.Context.Fixtures;

public class ProductFixture : IDisposable
{
    public ApplicationMemoryContextTest Context { get; set; }
    public ProductFixture()
    {
        Context = InMemoryDatabaseHelper.GetContext("ProductTestsDatabase");
        var tm1 = new TradeMark { Id = 1, Description = "Marca A" };
        var tm2 = new TradeMark { Id = 2, Description = "Marca B" };

        var h1 = new HierarchyTree { Id = 1, Description = "Categoría 1" };
        var h2 = new HierarchyTree { Id = 2, Description = "Categoría 2" };

        var p1 = new Product
        {
            Id = 1,
            Name = "Producto Principal",
            Description = "Producto principal con muchas relaciones",
            Price = 100,
            Stock = 10,
            TradeMark = tm1,
            HierarchyTree = h1,
            ImageProducts = new List<ImageProduct>
            {
                new (){ Id = 1, Url = "img1.jpg" },
                new (){ Id = 2, Url = "img2.jpg" }
            },
            AtributesProduct = new List<AtributesProduct>
            {
                new() { Id = 1, Atribute = new Atribute { Id = 1, Description = "Color" }, Value = "Rojo" },
                new() { Id = 2, Atribute = new Atribute { Id = 2, Description = "Tamaño" }, Value = "Grande" }
            }
        };

        var pub1 = new Publication
        {
            Id = 1,
            Title = "Publicación 1",
            CreateAt = DateTime.Now.AddDays(-2),
            IsActive = true,
            Product = p1,
            Comments = new List<Comment>
            {
                new()
                {
                    Id = 1,
                    Text = "Excelente",
                    StarRating = 5,
                    CreatedAt = DateTime.Now.AddDays(-1),
                    ImageComments = new List<ImageComment>
                    {
                        new() { Id = 1, Url = "imgcomment1.jpg" }
                    }
                },
                new()
                {
                    Id = 2,
                    Text = "Bueno",
                    StarRating = 4,
                    CreatedAt = DateTime.Now.AddDays(-1)
                }
            },
            PaymentMethods = new List<PaymentMethod>
            {
                new() {
                    Id = 1,
                    PaymentTypeId = 1,
                    IsActive = true,
                    PaymentMethodType = new PaymentMethodType { Id = 1, Description = "Tarjeta", Logo = "logo1.png" },
                    PaymentMethodConfiguration = new List<PaymentMethodConfiguration>
                    {
                        new () { Id = 1, Installments = 3, InstallmentRate = 1.5m }
                    }
                },
                new() {
                    Id = 2,
                    PaymentTypeId = 2,
                    IsActive = true,
                    PaymentMethodType = new () { Id = 2, Description = "Efectivo", Logo = "logo2.png" }
                }
            }
        };

        p1.Publication = pub1;
        Context.TradeMarks.AddRange(tm1, tm2);
        Context.HierarchyTrees.AddRange(h1, h2);
        Context.Products.Add(p1);
        Context.Publications.Add(pub1);
        Context.SaveChanges();
    }

    public void Dispose()
    {
        Context.Dispose();
        GC.SuppressFinalize(this);
    }
}
