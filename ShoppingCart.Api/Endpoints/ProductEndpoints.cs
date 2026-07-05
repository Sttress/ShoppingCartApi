using MediatR;
using ShoppingCart.Api.Common;
using ShoppingCart.Application.Products.Queries.GetProductById;
using ShoppingCart.Application.Products.Queries.GetProducts;

namespace ShoppingCart.Api.Endpoints;

public static class ProductEndpoints
{
    public static IEndpointRouteBuilder MapProductEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/products").WithTags("Products");

        group.MapGet("/", async (ISender sender, int page = 1, int pageSize = 10, CancellationToken cancellationToken = default) =>
        {
            var result = await sender.Send(new GetProductsQuery(page, pageSize), cancellationToken);
            return result.ToHttpResult();
        });

        group.MapGet("/{id:guid}", async (Guid id, ISender sender, CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new GetProductByIdQuery(id), cancellationToken);
            return result.ToHttpResult();
        });

        return app;
    }
}
