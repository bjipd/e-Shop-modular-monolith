
namespace Catalog.Products.Features.UpdateProduct
{
    public record UpdateProductCommand(ProductDto Dto) : ICommand<UpdateProductResult>;

    public record UpdateProductResult(bool Issuccess);
    public class UpdateProductHandler(CatalogDbContext context) 
    : ICommandHandler<UpdateProductCommand, UpdateProductResult>
    {
        public async Task<UpdateProductResult> Handle(UpdateProductCommand command, CancellationToken cancellationToken)
        {
            //Update product entity 
            // save to database 
            // return result
            var product = await context.Products.FindAsync([command.Dto.Id], cancellationToken: cancellationToken);

            if(product is null)
            {
                throw new Exception($"Product not found : {command.Dto.Id}");
            }

            UpdateProductWithNewValues(product, command.Dto);

            context.Products.Update(product);

            await context.SaveChangesAsync();

            return new UpdateProductResult(true);
        }

         private void UpdateProductWithNewValues(Product product, ProductDto Dto)
        {
            product.Update(
                Dto.Name,
                Dto.Category,
                Dto.Description,
                Dto.ImageFile,
                Dto.Price
            );
        }
    }
}