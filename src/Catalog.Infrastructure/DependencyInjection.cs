using Catalog.Application.Abstractions.Caching;
using Catalog.Application.Abstractions.Data;
using Catalog.Infrastructure.Cache;
using Catalog.Infrastructure.Persistence.Context;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Catalog.Infrastructure.Persistence;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        // var connectionString = configuration.GetConnectionString("DefaultConnection");
        
        var sqliteConnection = new SqliteConnection("Data Source=:memory:");
        sqliteConnection.Open();

        services.AddSingleton(sqliteConnection);
        
        services.AddDbContext<AppDbContext>(options => options.UseSqlite(sqliteConnection));
        services.AddScoped<ICatalogDbContext>(sp => sp.GetRequiredService<AppDbContext>());
        services.AddHybridCache(options =>
        {
            options.DefaultEntryOptions = new HybridCacheEntryOptions
            {
                LocalCacheExpiration = TimeSpan.FromSeconds(10)
            };
        });
        services.AddSingleton<ICacheService, HybridCacheService>();
        
        return services;
    }
}