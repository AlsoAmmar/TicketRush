using Catalog.Application.Abstractions.Data;
using Catalog.Domain.Events.Errors;
using Catalog.Domain.Venues;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Infrastructure.Persistence.Context;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options), ICatalogDbContext
{
    public DbSet<Venue> Venues { get; set; }
    public DbSet<Event> Events { get; set; }
    public DbSet<EventSeat> EventSeats { get; set; }
}