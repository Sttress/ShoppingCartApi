using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ShoppingCart.Domain;
using ShoppingCart.Persistence.Repositories;
using ShoppingCart.Persistence.Seed;

namespace ShoppingCart.Persistence;

public static class PersistenseExtension
{
    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(connectionString, npgsql => npgsql.EnableRetryOnFailure()));
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddHostedService<DatabaseSeedHostedService>();

        return services;
    }
}
