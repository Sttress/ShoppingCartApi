using ShoppingCart.Domain.Coupons;

namespace ShoppingCart.Domain.Tests.Coupons;

public class CupomTests
{
    [Fact]
    public void Constructor_WithPercentageType_SetsPropertiesCorrectly()
    {
        var expiration = new DateTime(2027, 12, 31, 23, 59, 59, DateTimeKind.Utc);

        var cupom = new Cupom("BEMVINDO10", expiration, 10m, DiscountType.Percentage);

        Assert.NotEqual(Guid.Empty, cupom.Id);
        Assert.Equal("BEMVINDO10", cupom.CouponCode);
        Assert.Equal(expiration, cupom.Expiration);
        Assert.Equal(10m, cupom.DiscountValue);
        Assert.Equal(DiscountType.Percentage, cupom.DiscountType);
    }

    [Fact]
    public void Constructor_WithFixedAmountType_SetsPropertiesCorrectly()
    {
        var expiration = new DateTime(2027, 12, 31, 23, 59, 59, DateTimeKind.Utc);

        var cupom = new Cupom("DESCONTO5", expiration, 5m, DiscountType.FixedAmount);

        Assert.Equal(5m, cupom.DiscountValue);
        Assert.Equal(DiscountType.FixedAmount, cupom.DiscountType);
    }

    [Fact]
    public void IsExpired_WithFutureExpiration_ReturnsFalse()
    {
        var cupom = new Cupom("PROMO10", DateTime.UtcNow.AddDays(1), 10m, DiscountType.Percentage);

        Assert.False(cupom.IsExpired);
    }

    [Fact]
    public void IsExpired_WithPastExpiration_ReturnsTrue()
    {
        var cupom = new Cupom("VENCIDO", DateTime.UtcNow.AddDays(-1), 10m, DiscountType.Percentage);

        Assert.True(cupom.IsExpired);
    }
}
