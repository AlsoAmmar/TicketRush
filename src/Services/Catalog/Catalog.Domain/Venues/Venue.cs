using Catalog.Domain.Common;

namespace Catalog.Domain.Venues;

public class Venue : Entity
{
    public string Name { get; set; } = "";
    public List<Seat> Seats { get; set; } = [];
}