namespace ShoppingCart.Domain.Coupons;

public interface ICupomRepository
{
    Task<Cupom?> GetByCodeAsync(string couponCode, CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<Cupom> Items, int TotalCount)> GetPagedAsync(int page, int pageSize, CancellationToken cancellationToken = default);
}
