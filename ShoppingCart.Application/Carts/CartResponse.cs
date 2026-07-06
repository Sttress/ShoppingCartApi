namespace ShoppingCart.Application.Carts;

public sealed record CartResponse(
    Guid Id,
    IReadOnlyList<CartItemResponse> Items,
    string? CouponCode,
    decimal SubTotal,
    decimal Discount,
    decimal TotalPrice,
    string Status);
