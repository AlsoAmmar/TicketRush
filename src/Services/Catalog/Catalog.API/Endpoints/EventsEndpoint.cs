using Catalog.API.Extensions;
using Catalog.Application.Abstractions.Features;
using Catalog.Application.Features.Events.Queries.GetEvents;
using Catalog.Application.Features.Events.Queries.GetEventById;
using Catalog.Application.Features.Events.Queries.GetEventSeats;
using Common.Result;
using EventSeatDto = Catalog.Application.Features.Events.Queries.GetEventSeats.EventSeatDto;

namespace Catalog.API.Endpoints;

public static class EventsEndpoint
{
    public static IEndpointRouteBuilder MapEventsEndpoint(this IEndpointRouteBuilder app)
    {
        var eventGroup = app.MapGroup("/api/events");

        eventGroup.MapGet("/", async (IQueryHandler<GetEventQuery, List<EventSummeryDto>?> handler) =>
        {
            var events = await handler.Handle(new GetEventQuery());
            return events != null ? Results.Ok(events) : Results.Empty;
        });

        eventGroup.MapGet("/{id:guid}", async (Guid id, IQueryHandler<GetEventByIdQuery, Result<EventDto>> handler) =>
        {
            var result = await handler.Handle(new  GetEventByIdQuery { Id = id });
            return result! switch
            {
                EventDto eventDto => Results.Ok(eventDto),
                Error error => error.Match(),
            };
        });

        eventGroup.MapGet("/{id:guid}/seats", async (Guid id, IQueryHandler<GetEventSeatsQuery, Result<List<EventSeatDto>>> handler) =>
        {
            Result<List<EventSeatDto>> result = await handler.Handle(new GetEventSeatsQuery { Id = id });
            return result! switch
            {
                List<EventSeatDto> eventSeatsDtos => Results.Ok(eventSeatsDtos),
                Error error => error.Match()
            };
        });
        
        return app;
    }
}