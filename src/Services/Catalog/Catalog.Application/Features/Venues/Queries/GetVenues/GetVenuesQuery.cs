using Catalog.Application.Abstractions.Features;

namespace Catalog.Application.Features.Venues.Queries.GetVenues;

public class GetVenuesQuery : IQuery<List<VenueSummaryDto>> { }