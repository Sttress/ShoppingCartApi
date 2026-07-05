using MediatR;
using ShoppingCart.Api.Common;
using ShoppingCart.Application.Coupons.Queries.GetCupomByCode;
using ShoppingCart.Application.Coupons.Queries.GetCupons;

namespace ShoppingCart.Api.Endpoints;

public static class CupomEndpoints
{
    public static IEndpointRouteBuilder MapCupomEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/cupons").WithTags("Cupons");

        group.MapGet("/", async (ISender sender, int page = 1, int pageSize = 10, CancellationToken cancellationToken = default) =>
        {
            var result = await sender.Send(new GetCuponsQuery(page, pageSize), cancellationToken);
            return result.ToHttpResult();
        });

        group.MapGet("/{code}", async (string code, ISender sender, CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new GetCupomByCodeQuery(code), cancellationToken);
            return result.ToHttpResult();
        });

        return app;
    }
}
