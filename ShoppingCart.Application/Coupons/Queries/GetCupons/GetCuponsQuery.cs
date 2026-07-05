using MediatR;
using ShoppingCart.Application.Common;

namespace ShoppingCart.Application.Coupons.Queries.GetCupons;

public sealed record GetCuponsQuery(int Page = 1, int PageSize = 10) : IRequest<Result<PagedResult<CupomResponse>>>;
