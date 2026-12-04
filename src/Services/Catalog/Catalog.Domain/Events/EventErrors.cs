using Common.Result;

namespace Catalog.Domain.Events;

public static class EventErrors
{
    public static class Codes
    {
        public const string NotFoundCode = "Events.NotFound";
        public const string AlreadyCancelledCode = "Events.AlreadyCancelled";
    }

    public static Error NotFound(Guid id) => new(Codes.NotFoundCode, $"The event with id {id} was not found");
    public static Error AlreadyCancelled => new(Codes.AlreadyCancelledCode, "The event is already cancelled");
}