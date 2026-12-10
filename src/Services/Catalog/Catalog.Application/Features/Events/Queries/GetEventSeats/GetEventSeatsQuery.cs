using Catalog.Application.Abstractions.Features;
using Common.Result;

namespace Catalog.Application.Features.Events.Queries.GetEventSeats;

public class GetEventSeatsQuery : IQuery<Result<List<EventSeatDto>>>
{
    public Guid EventId { get; set; }
}