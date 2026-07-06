using Microsoft.EntityFrameworkCore;
using ShoppingCart.Domain.Carts;

namespace ShoppingCart.Persistence.Repositories;

public class CartRepository(AppDbContext context) : ICartRepository
{
    public void Add(Cart cart) => context.Carts.Add(cart);

    public async Task<(IReadOnlyList<Cart> Items, int TotalCount)> GetPagedAsync(int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = context.Carts
            .AsNoTracking()
            .Include(c => c.Itens)
            .AsSplitQuery()
            .OrderByDescending(c => c.CreatedOn);

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);

        return (items, totalCount);
    }
}
