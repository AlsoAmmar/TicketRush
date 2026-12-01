using Catalog.Application.Abstractions.Features;
using Catalog.Application.Features.Events.Queries.GetEvent;

namespace Catalog.API.Endpoints;

public static class EventsEndpoint
{
    public static IEndpointRouteBuilder MapEventsEndpoint(this IEndpointRouteBuilder app)
    {
        var eventGroup = app.MapGroup("/api/events");

        eventGroup.MapGet("/", async (IQueryHandler<GetEventQuery, List<EventSummeryDto>> handler, CancellationToken ct) =>
        {
            var events = await handler.Handle(new GetEventQuery());
            return Results.Ok(events);
        });
        
        return app;
    }
}