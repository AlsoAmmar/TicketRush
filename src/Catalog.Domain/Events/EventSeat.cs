using Catalog.Domain.Common;
using Catalog.Domain.Events.Enums;
using Catalog.Domain.Venues;

namespace Catalog.Domain.Events;

public class EventSeat : Entity
{
    public Guid EventId { get; set; }
    public Guid SeatId { get; set; }
    public Seat Seat { get; set; } = null!;
    public decimal Price { get; set; }
    public SeatStatus Status { get; set; }
}