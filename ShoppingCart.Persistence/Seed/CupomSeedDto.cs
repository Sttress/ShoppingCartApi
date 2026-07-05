using ShoppingCart.Domain.Coupons;

namespace ShoppingCart.Persistence.Seed;

internal sealed class CupomSeedDto
{
    public string CouponCode { get; set; } = string.Empty;
    public DateTime Expiration { get; set; }
    public decimal DiscountValue { get; set; }
    public DiscountType DiscountType { get; set; }
}
