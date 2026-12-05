using Catalog.Application.Abstractions.Caching;
using Catalog.Application.Features.Events.Queries.GetEvents;
using Catalog.Application.Features.Events.Queries.GetEventSeats;
using Catalog.Infrastructure.Persistence.Context;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Catalog.UnitTests.Events;

public class EventTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly AppDbContext _dbContext;
    private readonly ICacheService _cache;

    public EventTests()
    {
        _connection = new SqliteConnection("Filename=:memory:");
        _connection.Open();
        
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(_connection).Options;

        _dbContext = new AppDbContext(options);
        _dbContext.Database.EnsureCreated();

        _cache = new FakeCacheService();
    }

    [Fact]
    public async Task HandleAsync_WhenNoProductExist_ReturnEmptyList()
    {
        var handler = new GetEventHandler(_dbContext, _cache);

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
    public ValueTask<T> GetOrCreateAsync<T>(string key, Func<CancellationToken, ValueTask<T>> factory, CancellationToken ct = default)
        => factory(ct);
    
    public Task RemoveAsync(string key)
        => Task.CompletedTask;
}