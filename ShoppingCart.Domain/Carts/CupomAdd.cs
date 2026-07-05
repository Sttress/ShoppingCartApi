using ShoppingCart.Domain.Coupons;

namespace ShoppingCart.Domain.Carts;

public sealed record CupomAdd(string CouponCode, DateTime Expiration, decimal DiscountValue, DiscountType DiscountType)
{
    public decimal CalculateDiscount(decimal subTotal)
    {
        var discount = DiscountType == DiscountType.Percentage
            ? subTotal * DiscountValue / 100m
            : DiscountValue;

        return Math.Round(Math.Min(discount, subTotal), 2);
    }
}