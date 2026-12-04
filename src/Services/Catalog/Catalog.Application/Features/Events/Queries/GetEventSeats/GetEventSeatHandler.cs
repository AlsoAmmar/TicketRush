using Catalog.Application.Abstractions.Caching;
using Catalog.Application.Abstractions.Data;
using Catalog.Application.Abstractions.Features;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Application.Features.Events.Queries.GetEventSeats;

public class GetEventSeatHandler(ICatalogDbContext db, ICacheService cache) : IQueryHandler<GetEventSeatsQuery, List<EventSeatDto>>
{
    public async Task<List<EventSeatDto>> Handle(GetEventSeatsQuery query)
    {
        string cacheKey = $"eventSeats:{query.Id}";

        List<EventSeatDto> eventSeats = await cache.GetOrCreateAsync(
            cacheKey,
            async ct => await db.EventSeats
                .Where(e => e.EventId == query.Id)
                .Select(e => new EventSeatDto(e.SeatId, e.Price, e.Status))
                .ToListAsync(ct)
        );
        
        return eventSeats;
    }
}