
namespace ShoppingCart.Domain.Carts;

public sealed class Cart : BaseEntity
{
    private readonly List<CartItem> _itens = new();
    public IReadOnlyList<CartItem> Itens => _itens.AsReadOnly(); 
    public CartStatus Status { get; set; } = CartStatus.Open;
    public CupomAdd? Cupom { get; private  set; }
    public decimal SubTotal  => Math.Round(_itens.Sum(e => e.TotalPrice),2);
    public decimal Discount => Cupom?.CalculateDiscount(SubTotal) ?? 0m;
    public decimal TotalPrice => SubTotal - Discount;
    
    protected Cart(){}

}