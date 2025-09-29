using MICRO.MERCADOLIBRE.DOMAIN.Dtos.GetProductById;
using MICRO.MERCADOLIBRE.DOMAIN.Entities;
using Microsoft.EntityFrameworkCore;
using static MICRO.MERCADOLIBRE.DOMAIN.Constants.AppConstants.ProductExtensionConstants;

namespace MICRO.MERCADOLIBRE.INFRAESTRUCTURE.Extensions.Entities;

public static class ProductExtension
{
    public static IQueryable<Product> AddNecessaryIncludesAndNavigators(this DbSet<Product> query)
        => query.Include(x => x.TradeMark)
                .Include(x => x.HierarchyTree)
                .Include(x => x.Publication)
                    .ThenInclude(pub => pub.Comments)
                        .ThenInclude(c => c.ImageComments)
                .Include(x => x.Publication)
                    .ThenInclude(pub => pub.PaymentMethods)
                        .ThenInclude(pm => pm.PaymentMethodType)
                .Include(x => x.Publication)
                    .ThenInclude(pub => pub.PaymentMethods)
                        .ThenInclude(pm => pm.PaymentMethodConfiguration)
                .Include(x => x.ImageProducts)
                .Include(x => x.AtributesProduct)
                    .ThenInclude(ap => ap.Atribute);

    public static IEnumerable<ProductDto> RelatedByTradeMark(this IQueryable<Product> products, Product product)
        => products.Where(p => p.TradeMarkId == product.TradeMarkId && p.Id != product.Id)
                   .Take(TakeValueForRelatedProducts)
                   .Select(p => new ProductDto
                   {
                       ProductId = p.Id,
                       Name = p.Name,
                       Price = p.Price,
                       Description = p.Description,
                       Image = p.ImageProducts.MapImageFromRelationalProduct()
                   });

    public static IEnumerable<ProductDto> RelatedBySeller(this IQueryable<Product> products, Product product)
        => products.Where(p => p.Publication.OwnerId == product.Publication.OwnerId && p.Id != product.Id)
                   .Take(TakeValueForRelatedProducts)
                   .Select(p => new ProductDto
                   {
                       ProductId = p.Id,
                       Name = p.Name,
                       Price = p.Price,
                       Description = p.Description,
                       Image = p.ImageProducts.MapImageFromRelationalProduct()
                   });

    public static IEnumerable<ProductDto> RelatedByHierarchy(this IQueryable<Product> products, Product product)
        => products.Where(p => p.HierarchyTreeId == product.HierarchyTreeId && p.Id != product.Id)
                   .Take(TakeValueForRelatedProducts)
                   .Select(p => new ProductDto
                   {
                       ProductId = p.Id,
                       Name = p.Name,
                       Price = p.Price,
                       Description = p.Description,
                       Image = p.ImageProducts.MapImageFromRelationalProduct()
                   });

    public static GetProductByIdResponseDto MapToGetProductByIdResponse(
        this Product product,
        IQueryable<Product> allProducts)
    {
        var publication = product.Publication;

        return new GetProductByIdResponseDto
        {
            ProductId = product.Id,
            Price = product.Price,
            Name = product.Name,
            Description = product.Description,
            Height = product.Height,
            Width = product.Width,
            Length = product.Length,
            Stock = product.Stock,
            HierarchyTreeId = product.HierarchyTreeId,
            TradeMarkDescription = product.TradeMark.Description,
            TradeMarkId = product.TradeMark.Id,
            ImageProducts = product.ImageProducts.MapImages(),
            AtributesProduct = product.AtributesProduct.MapAtributes(),
            ProductMetadata = new()
            {
                PublicationId = publication.Id,
                PublicationCreatedAt = publication.CreateAt,
                PublicationStatus = publication.IsActive,
                Comments = publication.Comments.MapTopComments(),
                PaymentMethods = publication.PaymentMethods.MapPaymentMethods()
            },
            RelatedProductsByTradeMark = allProducts.RelatedByTradeMark(product),
            RelatedProductsBySeller = allProducts.RelatedBySeller(product),
            RelatedProductsByHierarchy = allProducts.RelatedByHierarchy(product)
        };
    }

}
