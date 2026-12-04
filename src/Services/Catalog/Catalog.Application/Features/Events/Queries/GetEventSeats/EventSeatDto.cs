using Catalog.Domain.Events.Enums;

namespace Catalog.Application.Features.Events.Queries.GetEventSeats;

public record EventSeatDto(Guid Id, decimal Price, SeatStatus Status);