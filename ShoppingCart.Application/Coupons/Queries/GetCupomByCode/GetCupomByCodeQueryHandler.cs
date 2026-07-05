using MediatR;
using ShoppingCart.Application.Common;
using ShoppingCart.Domain;

namespace ShoppingCart.Application.Coupons.Queries.GetCupomByCode;

public sealed class GetCupomByCodeQueryHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<GetCupomByCodeQuery, Result<CupomResponse>>
{
    public async Task<Result<CupomResponse>> Handle(GetCupomByCodeQuery request, CancellationToken cancellationToken)
    {
        var cupom = await unitOfWork.Cupons.GetByCodeAsync(request.CouponCode, cancellationToken);

        if (cupom is null)
        {
            return Result.Failure<CupomResponse>(
                Error.NotFound("Cupom.NotFound", $"Cupom '{request.CouponCode}' não encontrado."));
        }

        return Result.Success(new CupomResponse(cupom.Id, cupom.CouponCode!, cupom.Expiration, cupom.DiscountValue, cupom.DiscountType));
    }
}
