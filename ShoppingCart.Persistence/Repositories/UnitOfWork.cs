using ShoppingCart.Domain;
using ShoppingCart.Domain.Coupons;
using ShoppingCart.Domain.Products;

namespace ShoppingCart.Persistence.Repositories;

public class UnitOfWork(AppDbContext context) : IUnitOfWork
{
    private IProductRepository? _products;
    private ICupomRepository? _cupons;

    public IProductRepository Products => _products ??= new ProductRepository(context);
    public ICupomRepository Cupons => _cupons ??= new CupomRepository(context);

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        context.SaveChangesAsync(cancellationToken);
}
