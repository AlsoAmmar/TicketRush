using Catalog.Domain.Events.Errors;
using Catalog.Domain.Venues;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Application.Abstractions.Data;

public interface ICatalogDbContext
{
    DbSet<Venue> Venues { get; set; }
    DbSet<Event> Events { get; set; }
    DbSet<EventSeat> EventSeats { get; set; }
    
    Task<int> SaveChangesAsync (CancellationToken cancellationToken);
}