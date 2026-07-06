using ShoppingCart.Application.Products.Queries.GetProductById;

namespace ShoppingCart.Application.Tests.Products.Queries.GetProductById;

public class GetProductByIdQueryValidatorTests
{
    private readonly GetProductByIdQueryValidator _validator = new();

    [Fact]
    public void Validate_WithNonEmptyId_HasNoErrors()
    {
        var result = _validator.Validate(new GetProductByIdQuery(Guid.NewGuid()));

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_WithEmptyId_HasError()
    {
        var result = _validator.Validate(new GetProductByIdQuery(Guid.Empty));

        Assert.False(result.IsValid);
    }
}
