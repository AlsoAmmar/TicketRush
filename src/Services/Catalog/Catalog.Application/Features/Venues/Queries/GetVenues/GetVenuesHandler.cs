using Catalog.Application.Abstractions.Caching;
using Catalog.Application.Abstractions.Data;
using Catalog.Application.Abstractions.Features;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Application.Features.Venues.Queries.GetVenues;

public class GetVenuesHandler(ICatalogDbContext db, ICacheService cache) : IQueryHandler<GetVenuesQuery, List<VenueSummaryDto>>
{
    public async Task<List<VenueSummaryDto>> Handle(GetVenuesQuery query)
    {
        string cacheKey = "venues";

        var venueSummary = await cache.GetOrCreateAsync(
            cacheKey,
            async ct => await db.Venues.AsNoTracking()
                .Select(v => new VenueSummaryDto(v.Id, v.Name, v.City, v.Seats.Count))
                .ToListAsync(ct));

        return venueSummary;
    }
}