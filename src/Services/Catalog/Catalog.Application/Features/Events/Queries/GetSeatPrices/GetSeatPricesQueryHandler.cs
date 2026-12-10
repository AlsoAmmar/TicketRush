using Catalog.Application.Abstractions.Caching;
using Catalog.Application.Abstractions.Data;
using Catalog.Application.Abstractions.Features;
using Catalog.Application.Features.Events.Queries.GetEventSeats;
using Catalog.Domain.Events.Errors;
using Common.Result;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Application.Features.Events.Queries.GetSeatPrices;

public class GetSeatPricesQueryHandler(ICatalogDbContext db, ICacheService cache) : IQueryHandler<GetSeatPricesQuery, Result<GetSeatPricesDto>>
{
    public async Task<Result<GetSeatPricesDto>> Handle(GetSeatPricesQuery query)
    {
        string cacheKey = $"eventSeats:{query.EventId}";

        try
        {
            List<EventSeatDto> eventSeats = await cache.GetOrCreateAsync(
                cacheKey,
                async ct => await db.EventSeats.AsNoTracking()
                    .Where(e => e.EventId == query.EventId)
                    .Join(db.Events, s => s.EventId, e => e.Id,
                        (s, e) => new EventSeatDto(s.SeatId, s.Price, s.Status, e.Status))
                    .ToListAsync(ct)
            );

            return new GetSeatPricesDto(query.EventId, [..eventSeats.Select(es => new SeatPriceDto(es.SeatId, es.Price))]);
        }
        catch (ArgumentNullException)
        {
            return EventErrors.NotFound(query.EventId);
        }
    }
}