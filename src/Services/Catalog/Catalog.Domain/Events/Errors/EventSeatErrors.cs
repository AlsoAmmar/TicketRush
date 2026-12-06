using Catalog.Domain.Common;
using Common.Result;

namespace Catalog.Domain.Events.Errors;

public static class EventSeatErrors
{
    public static Error NoSeatsRequested() => new(ErrorCodes.NoSeatsRequestedCode, "At least one seat must be requested");
}