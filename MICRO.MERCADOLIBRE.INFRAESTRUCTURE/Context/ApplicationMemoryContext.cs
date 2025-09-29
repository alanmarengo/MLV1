using MICRO.MERCADOLIBRE.DOMAIN.Entities;
using Microsoft.EntityFrameworkCore;

namespace MICRO.MERCADOLIBRE.INFRAESTRUCTURE.Context;

public class ApplicationMemoryContext : DbContext
{
    public DbSet<Publication> Publications { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Comment> Comments { get; set; }
    public DbSet<HierarchyTree> HierarchyTrees { get; set; }
    public DbSet<Atribute> Atributes { get; set; }
    public DbSet<AtributeHierarchy> AtributeHierarchies { get; set; }
    public DbSet<AtributesProduct> AtributesProducts { get; set; }
    public DbSet<ImageComment> ImageComments { get; set; }
    public DbSet<ImageProduct> ImageProducts { get; set; }
    public DbSet<PaymentMethod> PaymentMethods { get; set; }
    public DbSet<PaymentMethodType> PaymentMethodTypes { get; set; }
    public DbSet<TradeMark> TradeMarks { get; set; }
    public DbSet<PaymentMethodConfiguration> PaymentMethodConfigurations { get; set; }

    public ApplicationMemoryContext(DbContextOptions<ApplicationMemoryContext> options)
      : base(options)
    {
        
    }
}
