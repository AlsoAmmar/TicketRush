using Catalog.Domain.Common;
using Catalog.Domain.Events.Enums;
using Catalog.Domain.Venues;

namespace Catalog.Domain.Events;

public class Event : Entity
{
    public Guid VenueId { get; set; }
    public string Name { get; set; } = "";
    public DateTime StartsAt { get; set; }
    public List<EventSeat> EventSeats { get; set; } = [];
    public EventStatus Status { get; set; }
}