using Catalog.Application.Abstractions.Features;
using Common.Result;

namespace Catalog.Application.Features.Venues.Queries.GetVenueById;

public class GetVenueByIdQuery : IQuery<Result<VenueDto>>
{
    public Guid Id { get; set; }
}