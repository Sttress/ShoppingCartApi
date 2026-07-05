using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace ShoppingCart.Persistence.Seed;

public sealed class DatabaseSeedHostedService(IServiceProvider serviceProvider) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        await context.Database.MigrateAsync(cancellationToken);

        if (!await context.Products.AnyAsync(cancellationToken))
        {
            var products = await SeedDataLoader.LoadProductsAsync(cancellationToken);
            await context.Products.AddRangeAsync(products, cancellationToken);
        }

        if (!await context.Cupons.AnyAsync(cancellationToken))
        {
            var cupons = await SeedDataLoader.LoadCuponsAsync(cancellationToken);
            await context.Cupons.AddRangeAsync(cupons, cancellationToken);
        }

        await context.SaveChangesAsync(cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
