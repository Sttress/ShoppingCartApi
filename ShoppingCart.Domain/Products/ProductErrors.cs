namespace ShoppingCart.Domain.Products;

public static class ProductErrors
{
    public static Error NotFound(Guid id) =>
        Error.NotFound("Product.NotFound", $"Produto '{id}' não encontrado.");

    public static Error InsufficientStock(string productName) =>
        Error.Conflict("Product.InsufficientStock", $"Estoque insuficiente para o produto '{productName}'.");
}
