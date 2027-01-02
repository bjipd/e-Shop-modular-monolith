
namespace Catalog.Products.Features.GetProductByCategory
{
    //public record GetProductByCategoryRequest(string Category)
    public record GetProductByCategoryResponse(ProductDto Product);
    public class GetProductByCategoryEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapGet("/product/category/{Category}", async(string Category, ISender sender) =>
            {
                var result = await sender.Send(new GetProductByCategoryQuery(Category));
                var response = result.Adapt<GetProductByCategoryEndpoint>();
                return Results.Ok(response);
            }).WithName("GetProductByCategory")
            .Produces<GetProductByCategoryResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .WithSummary("Get Product By Category")
            .WithDescription("Get Product By Category");
        }
    }
}