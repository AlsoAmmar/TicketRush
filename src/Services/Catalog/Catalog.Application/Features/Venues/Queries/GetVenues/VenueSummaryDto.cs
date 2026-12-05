namespace Catalog.Application.Features.Venues.Queries.GetVenues;

public record VenueSummaryDto(Guid Id, string Name, string City, int Capacity);