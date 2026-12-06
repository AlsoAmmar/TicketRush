using Catalog.Domain.Common;
using Catalog.Domain.Events.Errors.Enums;
using Catalog.Domain.Venues;

namespace Catalog.Domain.Events.Errors;

public class Event : Entity
{
    public Guid VenueId { get; set; }
    public string Name { get; set; } = "";
    public DateTime StartsAt { get; set; }
    public List<EventSeat> EventSeats { get; set; } = [];
    public EventStatus Status { get; set; }
}