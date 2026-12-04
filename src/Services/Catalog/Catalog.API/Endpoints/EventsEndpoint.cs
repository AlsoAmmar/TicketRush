using Catalog.Application.Abstractions.Features;
using Catalog.Application.Features.Events.Queries.GetEvent;
using Catalog.Application.Features.Events.Queries.GetEventById;
using Catalog.Application.Features.Events.Queries.GetEventSeats;

namespace Catalog.API.Endpoints;

public static class EventsEndpoint
{
    public static IEndpointRouteBuilder MapEventsEndpoint(this IEndpointRouteBuilder app)
    {
        var eventGroup = app.MapGroup("/api/events");

        eventGroup.MapGet("/", async (IQueryHandler<GetEventQuery, List<EventSummeryDto>> handler) =>
        {
            var events = await handler.Handle(new GetEventQuery());
            return Results.Ok(events);
        });

        eventGroup.MapGet("/{id:guid}", async (Guid id, IQueryHandler<GetEventByIdQuery, EventDto?> handler) =>
        {
            var eventDto = await handler.Handle(new  GetEventByIdQuery { Id = id });
            return eventDto != null ? Results.Ok(eventDto) : Results.NotFound();
        });

        eventGroup.MapGet("/{id:guid}/seats", async (Guid id, IQueryHandler<GetEventSeatsQuery, List<EventSeatDto>> handler) =>
        {
            var eventSeatsDtos = await handler.Handle(new GetEventSeatsQuery { Id = id });
            return eventSeatsDtos;
        });
        
        return app;
    }
}