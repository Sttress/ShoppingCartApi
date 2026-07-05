using System.Text.Json;
using System.Text.Json.Serialization;
using ShoppingCart.Domain.Coupons;
using ShoppingCart.Domain.Products;

namespace ShoppingCart.Persistence.Seed;

internal static class SeedDataLoader
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public static async Task<IReadOnlyList<Product>> LoadProductsAsync(CancellationToken cancellationToken = default)
    {
        var dtos = await ReadAsync<ProductSeedDto>("products.json", cancellationToken);
        return dtos.Select(p => Product.Create(p.Name, p.Price, p.Quantity)).ToList();
    }

    public static async Task<IReadOnlyList<Cupom>> LoadCuponsAsync(CancellationToken cancellationToken = default)
    {
        var dtos = await ReadAsync<CupomSeedDto>("cupons.json", cancellationToken);
        return dtos.Select(c => new Cupom(c.CouponCode, c.Expiration, c.DiscountValue, c.DiscountType)).ToList();
    }

    private static async Task<List<T>> ReadAsync<T>(string fileName, CancellationToken cancellationToken)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Seed", fileName);
        await using var stream = File.OpenRead(path);
        var result = await JsonSerializer.DeserializeAsync<List<T>>(stream, Options, cancellationToken);
        return result ?? [];
    }
}
