using ShoppingCart.Domain.Coupons;

namespace ShoppingCart.Application.Coupons;

public sealed record CupomResponse(Guid Id, string CouponCode, DateTime Expiration, decimal DiscountValue, DiscountType DiscountType);
