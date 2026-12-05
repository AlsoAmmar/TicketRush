using Catalog.API.Extensions;
using Catalog.Application.Abstractions.Features;
using Catalog.Application.Features.Venues.Queries.GetVenueById;
using Catalog.Application.Features.Venues.Queries.GetVenues;
using Common.Result;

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

        venuesGroup.MapGet("/{id:guid}", async (Guid id, IQueryHandler<GetVenueByIdQuery, Result<VenueDto>> handler) =>
        {
            var result = await handler.Handle(new GetVenueByIdQuery { Id = id });
            return result! switch
            {
                VenueDto venueDto => Results.Ok(venueDto),
                Error error => error.Match()
            };
        });
        return app;
    }
}