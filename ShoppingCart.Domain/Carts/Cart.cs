namespace ShoppingCart.Domain.Carts;

public sealed class Cart : BaseEntity
{
    private readonly List<CartItem> _itens = new();
    public IReadOnlyList<CartItem> Itens => _itens.AsReadOnly();
    public CartStatus Status { get; private set; } = CartStatus.Open;
    public CupomAdd? Cupom { get; private set; }
    public decimal SubTotal => Math.Round(_itens.Sum(e => e.TotalPrice), 2);
    public decimal Discount => Cupom?.CalculateDiscount(SubTotal) ?? 0m;
    public decimal TotalPrice => SubTotal - Discount;

    protected Cart(){}

    public static Cart Create()
    {
        var cart = new Cart();
        cart.GenerateId();
        return cart;
    }

    public void AddItem(Guid productId, string productDescription, decimal unitPrice, int quantity)
    {
        var existingItem = _itens.FirstOrDefault(i => i.ProductId == productId);
        if (existingItem is not null)
        {
            existingItem.IncreaseQuantity(quantity);
            return;
        }

        _itens.Add(new CartItem(Id, productId, productDescription, unitPrice, quantity));
    }

    public void ApplyCoupon(CupomAdd cupom) => Cupom = cupom;

    public void Finish()
    {
        if (_itens.Count == 0)
        {
            throw new InvalidOperationException("Não é possível finalizar um carrinho sem itens.");
        }

        Status = CartStatus.Closed;
    }
}
