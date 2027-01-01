
namespace Catalog.Products.Features.GetProducts
{
    public record GetProductsQuery() : IQuery<GetProductsResult>;
    public record GetProductsResult(IEnumerable<ProductDto> Dtos);
    public class GetProductsHandler(CatalogDbContext db) : IQueryHandler<GetProductsQuery, GetProductsResult>
    {
        public async Task<GetProductsResult> Handle(GetProductsQuery request, CancellationToken cancellationToken)
        {
            //Get products using dbcontext 
            //Using results 
            var products = await db.Products.AsNoTracking().OrderBy(p => p.Name).ToListAsync(cancellationToken);

            //mapping entity to dtos using mapster
            var productDtos = products.Adapt<List<ProductDto>>();
            
            return new GetProductsResult(productDtos);
        }
    }
}