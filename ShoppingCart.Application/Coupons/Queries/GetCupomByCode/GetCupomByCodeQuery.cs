using ShoppingCart.Application.Common;

namespace ShoppingCart.Application.Coupons.Queries.GetCupomByCode;

public sealed record GetCupomByCodeQuery(string CouponCode) : IQuery<CupomResponse>;
