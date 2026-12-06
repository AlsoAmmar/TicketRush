using Catalog.Application.Abstractions.Caching;
using Catalog.Application.Abstractions.Data;
using Catalog.Application.Abstractions.Features;
using Catalog.Domain.Events.Errors;
using Common.Result;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Application.Features.Events.Queries.GetEventById;

public class GetEventByIdHandler(ICatalogDbContext db, ICacheService cache) : IQueryHandler<GetEventByIdQuery, Result<EventDto>>
{
    public async Task<Result<EventDto>> Handle(GetEventByIdQuery query)
    {
        string cacheKey = $"event:{query.Id}";

        EventDto? eventDto = await cache.GetOrCreateAsync(
            cacheKey,
            async ct => await db.Events.AsNoTracking()
                .Where(e => e.Id == query.Id)
                .Select(e => new EventDto(e.Name, e.StartsAt, e.EventSeats.Count, e.Status))
                .FirstOrDefaultAsync(ct));

        if (eventDto is null) return EventErrors.NotFound(query.Id);

        return eventDto;
    }
}