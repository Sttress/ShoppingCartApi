using ShoppingCart.Application.Common;
using ShoppingCart.Domain;
using ShoppingCart.Domain.Coupons;

namespace ShoppingCart.Application.Coupons.Queries.GetCupomByCode;

public sealed class GetCupomByCodeQueryHandler(IUnitOfWork unitOfWork)
    : IQueryHandler<GetCupomByCodeQuery, CupomResponse>
{
    public async Task<Result<CupomResponse>> Handle(GetCupomByCodeQuery request, CancellationToken cancellationToken)
    {
        var cupom = await unitOfWork.Cupons.GetByCodeAsync(request.CouponCode, cancellationToken);

        if (cupom is null)
        {
            return CupomErrors.NotFound(request.CouponCode);
        }

        return new CupomResponse(cupom.Id, cupom.CouponCode!, cupom.Expiration, cupom.DiscountValue, cupom.DiscountType);
    }
}
