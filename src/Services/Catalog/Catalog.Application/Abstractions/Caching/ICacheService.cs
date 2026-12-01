namespace Catalog.Application.Abstractions.Caching;

public interface ICacheService
{
    public ValueTask<T> GetOrCreateAsync<T> (string key, Func<CancellationToken, ValueTask<T>> factory, CancellationToken ct = default);
    public Task RemoveAsync (string key);
}