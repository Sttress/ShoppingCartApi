using FluentValidation;

namespace ShoppingCart.Application.Carts.Queries.GetCarts;

public sealed class GetCartsQueryValidator : AbstractValidator<GetCartsQuery>
{
    public GetCartsQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}
