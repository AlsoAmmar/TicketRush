namespace Catalog.Application.Abstractions.Caching;

public interface ICacheService
{
    public Task<T> GetOrCreateAsync<T> (string key, Func<Task<T>> factory);
    public Task RemoveAsync (string key);
}