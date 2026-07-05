namespace ShoppingCart.Domain.Carts;

public sealed class CartItem : BaseEntity
{

    public Guid CartId { get; private  set; }
    public int ProductId { get; set; }
    public string ProductDescription { get; private  set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; private set; }
    public  decimal TotalPrice => Math.Round(UnitPrice * Quantity, 2);
    
    protected CartItem(){}
    
    internal CartItem( 
        int productId, 
        string productDescription,
        decimal unitPrice,
        int quantity)
    {
        Id = Guid.NewGuid();
        ProductId = productId;
        ProductDescription = productDescription;
        UnitPrice = unitPrice;
        Quantity = quantity;
    }
    
    internal void DefineQuantity(int newQuantity) => Quantity = newQuantity;
}