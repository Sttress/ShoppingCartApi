namespace ShoppingCart.Application.Carts;

public sealed record CartItemResponse(Guid ProductId, string ProductDescription, decimal UnitPrice, int Quantity, decimal TotalPrice);
