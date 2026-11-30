namespace Catalog.Application.Abstractions.Caching;

public interface ICacheService
{
    public Task<T> GetOrCreateAsync<T> (string key, Func<Task<T>> factory, CancellationToken ct = default);
    public Task RemoveAsync (string key);
}