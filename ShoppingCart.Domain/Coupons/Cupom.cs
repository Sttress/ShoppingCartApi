namespace ShoppingCart.Domain.Coupons;

public sealed class Cupom : BaseEntity
{
    public string CouponCode { get; private set; } = string.Empty;
    public DateTime Expiration { get; private set; }
    public decimal DiscountValue { get; private set; }
    public DiscountType DiscountType { get; private set; }

    protected Cupom(){}

    public Cupom(string couponCode, DateTime expiration, decimal discountValue, DiscountType discountType)
    {
        GenerateId();
        CouponCode = couponCode;
        Expiration = expiration;
        DiscountValue = discountValue;
        DiscountType = discountType;
    }

    public bool IsExpired => Expiration < DateTime.UtcNow;
}
