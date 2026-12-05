namespace Catalog.Application.Features.Events.Queries.GetEvents;

public record EventSummeryDto(Guid EventId, Guid VenueId, string VenueName, DateTime StartsAt, int AvailableSeats);