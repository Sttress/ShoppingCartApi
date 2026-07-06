using FluentValidation;

namespace ShoppingCart.Application.Carts.Commands.CreateCart;

public sealed class CreateCartCommandValidator : AbstractValidator<CreateCartCommand>
{
    public CreateCartCommandValidator()
    {
        RuleFor(x => x.Items)
            .NotEmpty()
            .WithMessage("O carrinho precisa ter ao menos um item.");

        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.ProductId).NotEmpty();
            item.RuleFor(i => i.Quantity).GreaterThan(0);
        });

        RuleFor(x => x.CouponCode)
            .MaximumLength(50)
            .When(x => x.CouponCode is not null);
    }
}
