using ShoppingCart.Domain.Coupons;
using ShoppingCart.Domain.Products;

namespace ShoppingCart.Domain;

public interface IUnitOfWork
{
    IProductRepository Products { get; }
    ICupomRepository Cupons { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
