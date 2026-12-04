using Catalog.Application.Abstractions.Features;
using Common.Result;

namespace Catalog.Application.Features.Events.Queries.GetEventById;

public class GetEventByIdQuery : IQuery<Result<EventDto?>>
{
    public Guid Id { get; set; }
}