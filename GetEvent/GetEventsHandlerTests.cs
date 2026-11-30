using Catalog.Application.Features.Events.Queries.GetEvent;
using Catalog.Infrastructure.Context;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace GetEvent;

public class GetEventsHandlerTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly AppDbContext _dbContext;

    public GetEventsHandlerTests()
    {
        _connection = new SqliteConnection("Filename=:memory:");
        _connection.Open();
        
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(_connection).Options;

        _dbContext = new AppDbContext(options);
        _dbContext.Database.EnsureCreated();
    }

    [Fact]
    public async Task HandleAsync_WhenNoProductExist_ReturnEmptyList()
    {
        var handler = new GetEventHandler(_dbContext);

        var result = await handler.Handle(new GetEventQuery());
        
        Assert.Empty(result);
        Assert.NotNull(result);
    }
    
    public void Dispose()
    {
        throw new NotImplementedException();
    }
}