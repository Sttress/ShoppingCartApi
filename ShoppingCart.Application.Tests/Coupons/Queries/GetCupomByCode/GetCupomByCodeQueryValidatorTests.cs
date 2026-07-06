using ShoppingCart.Application.Coupons.Queries.GetCupomByCode;

namespace ShoppingCart.Application.Tests.Coupons.Queries.GetCupomByCode;

public class GetCupomByCodeQueryValidatorTests
{
    private readonly GetCupomByCodeQueryValidator _validator = new();

    [Fact]
    public void Validate_WithNonEmptyCode_HasNoErrors()
    {
        var result = _validator.Validate(new GetCupomByCodeQuery("BEMVINDO10"));

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_WithEmptyCode_HasError()
    {
        var result = _validator.Validate(new GetCupomByCodeQuery(""));

        Assert.False(result.IsValid);
    }

    [Fact]
    public void Validate_WithCodeTooLong_HasError()
    {
        var result = _validator.Validate(new GetCupomByCodeQuery(new string('A', 51)));

        Assert.False(result.IsValid);
    }
}
