using MediatR;
using ShoppingCart.Api.Common;
using ShoppingCart.Application.Carts.Commands.CreateCart;
using ShoppingCart.Application.Carts.Queries.GetCarts;

namespace ShoppingCart.Api.Endpoints;

public static class CartEndpoints
{
    public static IEndpointRouteBuilder MapCartEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/carts").WithTags("Carts");

        group.MapGet("/", async (ISender sender, int page = 1, int pageSize = 10, CancellationToken cancellationToken = default) =>
        {
            var result = await sender.Send(new GetCartsQuery(page, pageSize), cancellationToken);
            return result.ToHttpResult();
        });

        group.MapPost("/", async (CreateCartCommand command, ISender sender, CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(command, cancellationToken);
            return result.ToHttpResult();
        });

        return app;
    }
}
