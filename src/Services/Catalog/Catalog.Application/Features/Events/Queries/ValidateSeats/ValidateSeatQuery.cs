using Catalog.Application.Abstractions.Features;
using Common.Result;

namespace Catalog.Application.Features.Events.Queries.ValidateSeats;

public class ValidateSeatQuery : IQuery<Result<ValidateSeatDto?>>
{
    public Guid EventId { get; set; }
    public IReadOnlyList<Guid> EventSeatIds { get; set; } = [];
}