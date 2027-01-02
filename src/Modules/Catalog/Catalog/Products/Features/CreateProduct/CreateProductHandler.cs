
namespace Catalog.Products.Features.CreateProduct
{
    //This class represents our create command handler and business logic operation

    public record CreateProductCommand(ProductDto Product): ICommand<CreateProductResult>;
    public record CreateProductResult(Guid Id);
    public class CreateProductHandler(CatalogDbContext context) 
    : ICommandHandler<CreateProductCommand, CreateProductResult>
    {
        public async Task<CreateProductResult> Handle(CreateProductCommand command, CancellationToken cancellationToken)
        {
            //Create product entity 
            // save to database 
            // return result
            var product = CreateProductEntity(command.Product);
            context.Products.Add(product);
            await context.SaveChangesAsync(cancellationToken);

            return new CreateProductResult(product.Id);
        }

        private Product CreateProductEntity(ProductDto dto)
        {
            var product = Product.Create(
                Guid.NewGuid(),
                dto.Name,
                dto.Category,
                dto.Description,
                dto.ImageFile,
                dto.Price
            );
            return product;
        }
    }
}