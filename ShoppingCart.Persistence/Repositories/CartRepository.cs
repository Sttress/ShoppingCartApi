using ShoppingCart.Domain.Carts;

namespace ShoppingCart.Persistence.Repositories;

public class CartRepository(AppDbContext context) : ICartRepository
{
    public void Add(Cart cart) => context.Carts.Add(cart);
}
