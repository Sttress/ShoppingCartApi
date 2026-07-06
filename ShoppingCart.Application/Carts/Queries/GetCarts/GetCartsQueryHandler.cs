using MediatR;
using ShoppingCart.Application.Common;
using ShoppingCart.Domain;

namespace ShoppingCart.Application.Carts.Queries.GetCarts;

public sealed class GetCartsQueryHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<GetCartsQuery, Result<PagedResult<CartResponse>>>
{
    public async Task<Result<PagedResult<CartResponse>>> Handle(GetCartsQuery request, CancellationToken cancellationToken)
    {
        var (items, totalCount) = await unitOfWork.Carts.GetPagedAsync(request.Page, request.PageSize, cancellationToken);

        var responses = items.Select(c => c.ToResponse()).ToList();

        return Result.Success(new PagedResult<CartResponse>(responses, request.Page, request.PageSize, totalCount));
    }
}
