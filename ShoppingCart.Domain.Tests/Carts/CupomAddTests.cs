using ShoppingCart.Domain.Carts;
using ShoppingCart.Domain.Coupons;

namespace ShoppingCart.Domain.Tests.Carts;

public class CupomAddTests
{
    [Fact]
    public void CalculateDiscount_WithPercentageType_ReturnsPercentageOfSubTotal()
    {
        var cupom = new CupomAdd("PROMO10", DateTime.UtcNow.AddDays(1), 10m, DiscountType.Percentage);

        var discount = cupom.CalculateDiscount(200m);

        Assert.Equal(20m, discount);
    }

    [Fact]
    public void CalculateDiscount_WithFixedAmountType_ReturnsFixedValue()
    {
        var cupom = new CupomAdd("DESCONTO5", DateTime.UtcNow.AddDays(1), 5m, DiscountType.FixedAmount);

        var discount = cupom.CalculateDiscount(200m);

        Assert.Equal(5m, discount);
    }

    [Fact]
    public void CalculateDiscount_WithFixedAmountGreaterThanSubTotal_CapsAtSubTotal()
    {
        var cupom = new CupomAdd("DESCONTAO", DateTime.UtcNow.AddDays(1), 500m, DiscountType.FixedAmount);

        var discount = cupom.CalculateDiscount(200m);

        Assert.Equal(200m, discount);
    }

    [Fact]
    public void CalculateDiscount_RoundsToTwoDecimalPlaces()
    {
        var cupom = new CupomAdd("PROMO15", DateTime.UtcNow.AddDays(1), 15m, DiscountType.Percentage);

        var discount = cupom.CalculateDiscount(33.33m);

        Assert.Equal(5.00m, discount);
    }

    [Fact]
    public void CalculateDiscount_WithZeroSubTotal_ReturnsZero()
    {
        var cupom = new CupomAdd("PROMO10", DateTime.UtcNow.AddDays(1), 10m, DiscountType.Percentage);

        var discount = cupom.CalculateDiscount(0m);

        Assert.Equal(0m, discount);
    }

    [Fact]
    public void IsExpired_WithFutureExpiration_ReturnsFalse()
    {
        var cupom = new CupomAdd("PROMO10", DateTime.UtcNow.AddDays(1), 10m, DiscountType.Percentage);

        Assert.False(cupom.IsExpired);
    }

    [Fact]
    public void IsExpired_WithPastExpiration_ReturnsTrue()
    {
        var cupom = new CupomAdd("VENCIDO", DateTime.UtcNow.AddDays(-1), 10m, DiscountType.Percentage);

        Assert.True(cupom.IsExpired);
    }

    [Fact]
    public void FromCupom_MapsAllFieldsCorrectly()
    {
        var expiration = new DateTime(2027, 12, 31, 23, 59, 59, DateTimeKind.Utc);
        var cupom = new Cupom("BEMVINDO10", expiration, 10m, DiscountType.Percentage);

        var cupomAdd = CupomAdd.FromCupom(cupom);

        Assert.Equal(cupom.CouponCode, cupomAdd.CouponCode);
        Assert.Equal(cupom.Expiration, cupomAdd.Expiration);
        Assert.Equal(cupom.DiscountValue, cupomAdd.DiscountValue);
        Assert.Equal(cupom.DiscountType, cupomAdd.DiscountType);
    }
}
