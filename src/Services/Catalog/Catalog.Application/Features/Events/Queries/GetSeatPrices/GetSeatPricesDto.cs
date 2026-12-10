namespace Catalog.Application.Features.Events.Queries.GetSeatPrices;

public record GetSeatPricesDto(Guid EventId, List<SeatPriceDto> SeatPrices);