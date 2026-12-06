using Catalog.Domain.Events.Errors;
using Catalog.Domain.Events.Errors.Enums;
using Catalog.Domain.Venues;

namespace Catalog.Application.Features.Events.Queries.GetEventById;

public record EventDto(string Name, DateTime StartDate, int SeatCount, EventStatus Status);