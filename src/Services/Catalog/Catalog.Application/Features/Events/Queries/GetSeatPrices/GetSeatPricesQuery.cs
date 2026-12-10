using Catalog.Application.Abstractions.Features;
using Common.Result;

namespace Catalog.Application.Features.Events.Queries.GetSeatPrices;

public class GetSeatPricesQuery : IQuery<Result<GetSeatPricesDto>>
{
    public Guid EventId { get; set; }
}