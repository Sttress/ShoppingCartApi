using ShoppingCart.Application.Products.Queries.GetProducts;

namespace ShoppingCart.Application.Tests.Products.Queries.GetProducts;

public class GetProductsQueryValidatorTests
{
    private readonly GetProductsQueryValidator _validator = new();

    [Theory]
    [InlineData(1, 10)]
    [InlineData(1, 1)]
    [InlineData(5, 100)]
    public void Validate_WithValidInput_HasNoErrors(int page, int pageSize)
    {
        var result = _validator.Validate(new GetProductsQuery(page, pageSize));

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_WithPageLessThanOne_HasError()
    {
        var result = _validator.Validate(new GetProductsQuery(0, 10));

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(GetProductsQuery.Page));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(101)]
    public void Validate_WithPageSizeOutOfRange_HasError(int pageSize)
    {
        var result = _validator.Validate(new GetProductsQuery(1, pageSize));

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(GetProductsQuery.PageSize));
    }
}
