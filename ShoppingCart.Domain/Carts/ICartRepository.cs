namespace ShoppingCart.Domain.Carts;

public interface ICartRepository
{
    void Add(Cart cart);
    Task<(IReadOnlyList<Cart> Items, int TotalCount)> GetPagedAsync(int page, int pageSize, CancellationToken cancellationToken = default);
}
