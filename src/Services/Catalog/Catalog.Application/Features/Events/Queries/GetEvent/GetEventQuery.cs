using Catalog.Application.Abstractions.Features;

namespace Catalog.Application.Features.Events.Queries.GetEvent;

public record GetEventQuery() : IQuery<List<EventSummeryDto>>;