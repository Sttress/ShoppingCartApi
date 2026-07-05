using FluentValidation;

namespace ShoppingCart.Application.Coupons.Queries.GetCupomByCode;

public sealed class GetCupomByCodeQueryValidator : AbstractValidator<GetCupomByCodeQuery>
{
    public GetCupomByCodeQueryValidator()
    {
        RuleFor(x => x.CouponCode).NotEmpty().MaximumLength(50);
    }
}
