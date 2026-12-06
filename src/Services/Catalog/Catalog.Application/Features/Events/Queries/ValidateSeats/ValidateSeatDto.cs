using Catalog.Domain.Venues;

namespace Catalog.Application.Features.Events.Queries.ValidateSeats;

public record ValidateSeatDto(bool AllValid, string EventName, DateTime StartsAt, List<SeatDto> Seats);