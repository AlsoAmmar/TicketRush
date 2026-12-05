namespace Catalog.Application.Features.Venues.Queries.GetVenueById;

public record VenueDto(Guid Id, string Name, string City, string Address, int Capacity);