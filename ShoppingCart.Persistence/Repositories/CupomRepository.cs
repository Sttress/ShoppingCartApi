using Microsoft.EntityFrameworkCore;
using ShoppingCart.Domain.Coupons;

namespace ShoppingCart.Persistence.Repositories;

public class CupomRepository(AppDbContext context) : ICupomRepository
{
    public Task<Cupom?> GetByCodeAsync(string couponCode, CancellationToken cancellationToken = default) =>
        context.Cupons.AsNoTracking().FirstOrDefaultAsync(c => c.CouponCode == couponCode, cancellationToken);

    public async Task<(IReadOnlyList<Cupom> Items, int TotalCount)> GetPagedAsync(int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = context.Cupons.AsNoTracking().OrderBy(c => c.CouponCode);

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);

        return (items, totalCount);
    }
}
