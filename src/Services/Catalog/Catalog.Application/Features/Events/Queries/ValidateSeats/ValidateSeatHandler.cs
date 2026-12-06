using Catalog.Application.Abstractions.Caching;
using Catalog.Application.Abstractions.Data;
using Catalog.Application.Abstractions.Features;
using Catalog.Application.Features.Events.Queries.GetEventById;
using Catalog.Application.Features.Events.Queries.GetEventSeats;
using Catalog.Domain.Events.Errors;
using Catalog.Domain.Events.Errors.Enums;
using Common.Result;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Application.Features.Events.Queries.ValidateSeats;

public class ValidateSeatHandler(ICatalogDbContext db, ICacheService cache) : IQueryHandler<ValidateSeatQuery, Result<ValidateSeatDto?>>
{
    public async Task<Result<ValidateSeatDto?>> Handle(ValidateSeatQuery query)
    {
        string cacheKey = $"event:{query.EventId}";
        var requestedIds = query.EventSeatIds.Distinct().ToList();

        if (requestedIds.Count == 0) return EventSeatErrors.NoSeatsRequested();

        var ev = await cache.GetOrCreateAsync(
            cacheKey,
            async ct => await db.Events.AsNoTracking()
                .Where(e => e.Id == query.EventId)
                .Select(e => new EventDto(e.Name, e.StartsAt, e.EventSeats.Count, e.Status))
                .FirstOrDefaultAsync(ct));

        if (ev is null) return EventErrors.NotFound(query.EventId);
        if (ev.Status == EventStatus.Cancelled) return EventErrors.AlreadyCancelled();

        var found = await db.EventSeats
            .Where(es => es.EventId == query.EventId && requestedIds.Contains(es.SeatId))
            .Select(s => new SeatDto(s.SeatId, s.Status == SeatStatus.Available, s.Price, s.Seat.Section, s.Seat.Row, s.Seat.Number))
            .ToListAsync();

        var foundIds = found.Select(s => s.Id).ToHashSet();
        var missing = requestedIds
            .Where(id => !foundIds.Contains(id))
            .Select(id => new SeatDto(id, false, 0m, "", "", ""));

        var seats = found.Concat(missing).ToList();

        return new ValidateSeatDto(
            AllValid: seats.All(s => s.IsAvailable),
            EventName: ev.Name,
            ev.StartDate,
            Seats: seats);
    }
}