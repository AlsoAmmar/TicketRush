using Catalog.Domain.Common;

namespace Catalog.Domain.Venues;

public class Seat : Entity
{
    public Guid VenueId { get; set; }
    public string Section { get; set; } = "";
    public string Row { get; set; } = "";
    public string Number { get; set; }  = "";
}