using Catalog.Application.Abstractions.Caching;
using Catalog.Application.Abstractions.Data;
using Catalog.Application.Abstractions.Features;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Application.Features.Events.Queries.GetEvents;

internal sealed class GetEventHandler(ICatalogDbContext db, ICacheService cache) : IQueryHandler<GetEventQuery, List<EventSummeryDto>>
{
    public async Task<List<EventSummeryDto>> Handle(GetEventQuery request)
    {
        var orphaned = await db.Events.Where(e => !db.Venues.Any(v => v.Id == e.VenueId)).CountAsync();
        
        Console.WriteLine($"{orphaned}");
        
        string cacheKey = "events";
        List<EventSummeryDto> eventSummery = await cache.GetOrCreateAsync(
            cacheKey,
            async ct => await (
            from events in db.Events.AsNoTracking()
            join venues in db.Venues.AsNoTracking()
            on events.VenueId equals venues.Id
            select new EventSummeryDto(
                events.Id,
                events.VenueId,
                venues.Name,
                events.StartsAt,
                events.EventSeats.Count
            )
        ).ToListAsync(cancellationToken: ct));
        
        return eventSummery;
    }
}