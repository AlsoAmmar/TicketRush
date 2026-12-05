using Catalog.Application.Abstractions.Features;

namespace Catalog.Application.Features.Events.Queries.GetEvents;

public record GetEventQuery() : IQuery<List<EventSummeryDto>?>;