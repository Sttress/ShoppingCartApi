using FluentValidation;

namespace ShoppingCart.Application.Coupons.Queries.GetCupons;

public sealed class GetCuponsQueryValidator : AbstractValidator<GetCuponsQuery>
{
    public GetCuponsQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}
