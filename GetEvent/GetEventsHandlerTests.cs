using Catalog.Application.Abstractions.Caching;
using Catalog.Application.Features.Events.Queries.GetEvent;
using Catalog.Infrastructure.Cache;
using Catalog.Infrastructure.Persistence.Context;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Xunit;

namespace GetEvent;

public class GetEventsHandlerTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly AppDbContext _dbContext;
    private readonly ICacheService cache;

    public GetEventsHandlerTests()
    {
        _connection = new SqliteConnection("Filename=:memory:");
        _connection.Open();
        
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(_connection).Options;

        _dbContext = new AppDbContext(options);
        _dbContext.Database.EnsureCreated();

        cache = new FakeCacheService();
    }

    [Fact]
    public async Task HandleAsync_WhenNoProductExist_ReturnEmptyList()
    {
        var handler = new GetEventHandler(_dbContext, cache);

        var result = await handler.Handle(new GetEventQuery());
        
        Assert.Empty(result);
        Assert.NotNull(result);
    }
    
    public void Dispose()
    {
        _dbContext.Dispose();
        _connection.Dispose();
    }
}

public class FakeCacheService : ICacheService
{
    public Task<T> GetOrCreateAsync<T>(string key, Func<Task<T>> factory, CancellationToken ct = default)
        => factory();

    public Task RemoveAsync(string key)
        => Task.CompletedTask;
}