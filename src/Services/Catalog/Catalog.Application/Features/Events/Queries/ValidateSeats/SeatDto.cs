using Catalog.Domain.Events.Enums;

namespace Catalog.Application.Features.Events.Queries.ValidateSeats;

public record SeatDto(Guid Id, bool IsAvailable, decimal Price, string Section, string Row, string Number);