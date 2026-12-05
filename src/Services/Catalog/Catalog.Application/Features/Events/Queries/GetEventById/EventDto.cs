using Catalog.Domain.Events;
using Catalog.Domain.Venues;

namespace Catalog.Application.Features.Events.Queries.GetEventById;

public record EventDto(string Name, DateTime StartDate, List<EventSeat> Seats);