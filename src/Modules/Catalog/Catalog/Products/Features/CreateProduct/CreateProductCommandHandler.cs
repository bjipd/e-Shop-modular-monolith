
using MediatR;

namespace Catalog.Products.Features.CreateProduct
{
    //This class represents our mediatr and business logic operation

    public record CreateProductCommand
    (string Name, List<string>Category, string Description, string ImageFile, Decimal Price)
    : IRequest<CreateProductResult>;
     
    public record CreateProductResult(Guid Id);
    public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, CreateProductResult>
    {
        public Task<CreateProductResult> Handle(CreateProductCommand command, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}