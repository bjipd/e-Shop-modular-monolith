
namespace Catalog.Products.Features.CreateProduct
{
    public record CreateProductRequest(ProductDto Product);
    public record CreateProductResponse(Guid Id);
    public class CreateProductEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPost("/products", async(CreateProductRequest request, ISender sender) =>
            {
                //We Map our user 'request' to becoming a command DTO 'CreateProductCommand'
                var command = request.Adapt<CreateProductCommand>();

                //sender.Send() asks MediatR to find the handler for CreateProductCommand which is CreateProductHandler
                //because it implements ICommandHandler<CreateProductCommand, CreateProductResult>.
                var result = await sender.Send(command);

                //This line copies the data from the result into a response. WHY? because we need the result ID
                var response = result.Adapt<CreateProductResponse>();

                //Lastly return the result ID 
                return Results.Created($"/products/{response.Id}", response);
            }).WithName("CreateProduct")
            .Produces<CreateProductResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .WithSummary("Create Product")
            .WithDescription("Create Product");
        }
    }
}