using Catalog.Domain.Events.Errors.Enums;

namespace Catalog.Application.Features.Events.Queries.ValidateSeats;

public record SeatDto(Guid Id, bool IsAvailable, decimal Price, string Section, string Row, string Number);