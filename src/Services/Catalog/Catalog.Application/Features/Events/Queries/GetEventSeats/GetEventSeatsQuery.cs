using Catalog.Application.Abstractions.Features;

namespace Catalog.Application.Features.Events.Queries.GetEventSeats;

public class GetEventSeatsQuery : IQuery<List<EventSeatDto>>
{
    public Guid Id { get; set; }
}