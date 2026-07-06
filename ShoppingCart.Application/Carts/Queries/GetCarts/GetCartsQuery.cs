using MediatR;
using ShoppingCart.Application.Common;

namespace ShoppingCart.Application.Carts.Queries.GetCarts;

public sealed record GetCartsQuery(int Page = 1, int PageSize = 10) : IRequest<Result<PagedResult<CartResponse>>>;
