using Catalog.Application.Abstractions.Features;

namespace Catalog.Application.Features.Events.Queries.GetEventById;

public class GetEventByIdQuery : IQuery<EventDto?>
{
    public Guid Id { get; set; }
}