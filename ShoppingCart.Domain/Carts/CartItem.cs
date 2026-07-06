namespace ShoppingCart.Domain.Carts;

public sealed class CartItem : BaseEntity
{
    public Guid CartId { get; private set; }
    public Guid ProductId { get; private set; }
    public string ProductDescription { get; private set; } = string.Empty;
    public decimal UnitPrice { get; private set; }
    public int Quantity { get; private set; }
    public decimal TotalPrice => Math.Round(UnitPrice * Quantity, 2);

    protected CartItem(){}

    internal CartItem(
        Guid cartId,
        Guid productId,
        string productDescription,
        decimal unitPrice,
        int quantity)
    {
        GenerateId();
        CartId = cartId;
        ProductId = productId;
        ProductDescription = productDescription;
        UnitPrice = unitPrice;
        Quantity = quantity;
    }

    internal void IncreaseQuantity(int amount) => Quantity += amount;
}
