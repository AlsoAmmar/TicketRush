using Catalog.Domain.Common;
using Common.Result;

namespace Catalog.Domain.Events.Errors;

public static class EventErrors
{
    public static Error NotFound(Guid id) => new(ErrorCodes.NotFoundCode, $"The event with id {id} was not found");
    public static Error AlreadyCancelled() => new(ErrorCodes.AlreadyCancelledCode, "The event is already cancelled");
}