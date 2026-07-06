using ShoppingCart.Application.Common;
using ShoppingCart.Domain;

namespace ShoppingCart.Application.Coupons.Queries.GetCupons;

public sealed class GetCuponsQueryHandler(IUnitOfWork unitOfWork)
    : IQueryHandler<GetCuponsQuery, PagedResult<CupomResponse>>
{
    public async Task<Result<PagedResult<CupomResponse>>> Handle(GetCuponsQuery request, CancellationToken cancellationToken)
    {
        var (items, totalCount) = await unitOfWork.Cupons.GetPagedAsync(request.Page, request.PageSize, cancellationToken);

        var responses = items
            .Select(c => new CupomResponse(c.Id, c.CouponCode!, c.Expiration, c.DiscountValue, c.DiscountType))
            .ToList();

        return new PagedResult<CupomResponse>(responses, request.Page, request.PageSize, totalCount);
    }
}
