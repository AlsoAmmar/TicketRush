using Catalog.Application.Abstractions.Caching;
using Microsoft.Extensions.Caching.Hybrid;

namespace Catalog.Infrastructure.Cache;

public class HybridCacheService(HybridCache cache) : ICacheService
{
    public async ValueTask<T> GetOrCreateAsync<T>(string key, Func<CancellationToken, ValueTask<T>> factory, CancellationToken ct = default)
    {
        return await cache.GetOrCreateAsync(key, factory, cancellationToken: ct);
    }

    public async Task RemoveAsync(string key)
    {
        await cache.RemoveAsync(key);
    }
}