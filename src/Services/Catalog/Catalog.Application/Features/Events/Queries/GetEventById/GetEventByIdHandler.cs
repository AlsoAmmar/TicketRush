using Catalog.Application.Abstractions.Caching;
using Catalog.Application.Abstractions.Data;
using Catalog.Application.Abstractions.Features;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Application.Features.Events.Queries.GetEventById;

public class GetEventByIdHandler(ICatalogDbContext db, ICacheService cache) : IQueryHandler<GetEventByIdQuery, EventDto?>
{
    public async Task<EventDto?> Handle(GetEventByIdQuery query)
    {
        string cacheKey = $"event:{query.Id}";

        EventDto? eventDto = await cache.GetOrCreateAsync(
            cacheKey,
            async ct => await db.Events
                .Where(e => e.Id == query.Id)
                .Select(e => new EventDto(e.Name, e.StartsAt, e.Seats))
                .FirstOrDefaultAsync(ct));
        
        return eventDto;
    }
}