namespace ShoppingCart.Application.Products;

public sealed record ProductResponse(Guid Id, string Name, decimal Price, int Quantity);
