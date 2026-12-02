using Catalog.Application.Abstractions.Features;
using Catalog.Application.Features.Events.Queries.GetEvent;
using Catalog.Application.Features.Events.Queries.GetEventById;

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

        

        eventGroup.MapGet("/{id:guid}", async (Guid id, IQueryHandler<GetEventByIdQuery, EventDto?> handler, CancellationToken ct) =>
        {
            var eventDto = await handler.Handle(new  GetEventByIdQuery { Id = id });
            return eventDto != null ? Results.Ok(eventDto) : Results.NotFound();
        });
        
        return app;
    }
}