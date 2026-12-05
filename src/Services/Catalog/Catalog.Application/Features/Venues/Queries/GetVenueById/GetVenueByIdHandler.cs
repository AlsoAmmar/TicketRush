using Catalog.Application.Abstractions.Caching;
using Catalog.Application.Abstractions.Data;
using Catalog.Application.Abstractions.Features;
using Catalog.Domain.Venues;
using Common.Result;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Application.Features.Venues.Queries.GetVenueById;

public class GetVenueByIdHandler(ICatalogDbContext db, ICacheService cache) : IQueryHandler<GetVenueByIdQuery, Result<VenueDto>>
{
    public async Task<Result<VenueDto>> Handle(GetVenueByIdQuery query)
    {
        string cacheKey = $"venue:{query.Id}";
        
        VenueDto? venueDto = await cache.GetOrCreateAsync(
            cacheKey,
            async ct => await db.Venues.AsNoTracking()
                .Where(v => v.Id == query.Id)
                .Select(v => new VenueDto(v.Id, v.Name, v.City, v.Address, v.Seats.Count))
                .FirstOrDefaultAsync(ct));

        if (venueDto is null) return VenueErrors.NotFound(query.Id);

        return venueDto;
    }
}