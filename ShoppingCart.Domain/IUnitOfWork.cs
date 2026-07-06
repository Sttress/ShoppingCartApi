using ShoppingCart.Domain.Carts;
using ShoppingCart.Domain.Coupons;
using ShoppingCart.Domain.Products;

namespace ShoppingCart.Domain;

public interface IUnitOfWork
{
    IProductRepository Products { get; }
    ICupomRepository Cupons { get; }
    ICartRepository Carts { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
