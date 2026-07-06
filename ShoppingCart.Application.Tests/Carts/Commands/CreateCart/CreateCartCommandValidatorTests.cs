using ShoppingCart.Application.Carts.Commands.CreateCart;

namespace ShoppingCart.Application.Tests.Carts.Commands.CreateCart;

public class CreateCartCommandValidatorTests
{
    private readonly CreateCartCommandValidator _validator = new();

    [Fact]
    public void Validate_WithAtLeastOneValidItem_HasNoErrors()
    {
        var command = new CreateCartCommand([new CreateCartItemRequest(Guid.NewGuid(), 1)], null);

        var result = _validator.Validate(command);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_WithNoItems_HasError()
    {
        var command = new CreateCartCommand([], null);

        var result = _validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateCartCommand.Items));
    }

    [Fact]
    public void Validate_WithEmptyProductId_HasError()
    {
        var command = new CreateCartCommand([new CreateCartItemRequest(Guid.Empty, 1)], null);

        var result = _validator.Validate(command);

        Assert.False(result.IsValid);
    }

    [Fact]
    public void Validate_WithNonPositiveQuantity_HasError()
    {
        var command = new CreateCartCommand([new CreateCartItemRequest(Guid.NewGuid(), 0)], null);

        var result = _validator.Validate(command);

        Assert.False(result.IsValid);
    }

    [Fact]
    public void Validate_WithCouponCodeTooLong_HasError()
    {
        var command = new CreateCartCommand([new CreateCartItemRequest(Guid.NewGuid(), 1)], new string('A', 51));

        var result = _validator.Validate(command);

        Assert.False(result.IsValid);
    }
}
