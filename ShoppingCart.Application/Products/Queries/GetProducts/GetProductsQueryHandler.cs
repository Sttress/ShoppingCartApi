using MediatR;
using ShoppingCart.Application.Common;
using ShoppingCart.Domain;

namespace ShoppingCart.Application.Products.Queries.GetProducts;

public sealed class GetProductsQueryHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<GetProductsQuery, Result<PagedResult<ProductResponse>>>
{
    public async Task<Result<PagedResult<ProductResponse>>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
    {
        var (items, totalCount) = await unitOfWork.Products.GetPagedAsync(request.Page, request.PageSize, cancellationToken);

        var responses = items
            .Select(p => new ProductResponse(p.Id, p.Name, p.Price, p.Quantity))
            .ToList();

        return Result.Success(new PagedResult<ProductResponse>(responses, request.Page, request.PageSize, totalCount));
    }
}
