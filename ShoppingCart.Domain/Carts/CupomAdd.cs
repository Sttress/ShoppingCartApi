using ShoppingCart.Domain.Coupons;

namespace ShoppingCart.Domain.Carts;

public sealed record CupomAdd(string CouponCode, DateTime Expiration, decimal DiscountValue, DiscountType DiscountType)
{
    public bool IsExpired => Expiration < DateTime.UtcNow;

    public static CupomAdd FromCupom(Cupom cupom) =>
        new(cupom.CouponCode, cupom.Expiration, cupom.DiscountValue, cupom.DiscountType);

    public decimal CalculateDiscount(decimal subTotal)
    {
        var discount = DiscountType == DiscountType.Percentage
            ? subTotal * DiscountValue / 100m
            : DiscountValue;

        return Math.Round(Math.Min(discount, subTotal), 2);
    }
}
