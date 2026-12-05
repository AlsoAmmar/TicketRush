using Catalog.Application.Abstractions.Features;
using Catalog.Application.Features.Venues.Queries.GetVenues;

namespace Catalog.API.Endpoints;

public static class VenuesEndpoints
{
    public static IEndpointRouteBuilder MapVenuesEndpoint(this IEndpointRouteBuilder app)
    {
        var venuesGroup = app.MapGroup("/api/venues");

        venuesGroup.MapGet("/", async (IQueryHandler<GetVenuesQuery, List<VenueSummaryDto>> handler) =>
        {
            var venues = await handler.Handle(new GetVenuesQuery());
            return Results.Ok(venues);
        });
        
        return app;
    }
}