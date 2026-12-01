using Catalog.Application.Abstractions.Caching;
using Catalog.Application.Abstractions.Data;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Application.Features.Events.Queries.GetEvent;

public class GetEventHandler(ICatalogDbContext db, ICacheService cache)
{
    public async Task<List<EventSummeryDto>> Handle(GetEventQuery request)
    {
        string cacheKey = "events";
        List<EventSummeryDto> eventSummery = await cache.GetOrCreateAsync(cacheKey, async entry => await (
            from events in db.Events.AsNoTracking()
            join venues in db.Venues.AsNoTracking()
                on events.VenueId equals venues.Id
            select new EventSummeryDto(
                events.Id,
                events.VenueId,
                venues.Name,
                events.StartsAt,
                events.Seats.Count
            )
        ).ToListAsync(cancellationToken: entry));

        return eventSummery;
    }
}