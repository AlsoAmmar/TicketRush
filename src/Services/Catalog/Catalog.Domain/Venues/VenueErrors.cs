using Catalog.Domain.Common;
using Common.Result;

namespace Catalog.Domain.Venues;

public static class VenueErrors
{
    public static Error NotFound(Guid id) => new Error(ErrorCodes.NotFoundCode, $"The venue with Id {id} was not found");
}