using Catalog.Domain.Events.Errors.Enums;

namespace Catalog.Application.Features.Events.Queries.GetEventSeats;

public record EventSeatDto(Guid SeatId, decimal Price, SeatStatus SeatStatus, EventStatus EventStatus);