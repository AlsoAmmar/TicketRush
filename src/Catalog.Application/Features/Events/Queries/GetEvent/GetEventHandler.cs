using Catalog.Application.Abstractions.Data;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Application.Features.Events.Queries.GetEvent;

public class GetEventHandler(ICatalogDbContext db)
{
    public async Task<List<EventSummeryDto>> Handle(GetEventQuery request)
    {
        List<EventSummeryDto> eventSummery = await (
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
            ).ToListAsync();

        return eventSummery;
    }
}