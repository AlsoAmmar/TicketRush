using Catalog.Domain.Events.Errors;
using Catalog.Domain.Events.Errors.Enums;
using Catalog.Domain.Venues;
using Catalog.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Catalog.Infrastructure.Persistence;

public static class DataSeed
{
    public static async Task SeedDatabaseAsync(this IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        await context.Database.EnsureCreatedAsync();

        if (await context.Venues.AnyAsync())
            return;

        var venue1 = new Venue
        {
            Name = "Cairo Conference Hall",
            City = "Cairo",
            Address = "El Gezira, Zamalek",
            Seats =
            [
                new() { Section = "VIP",     Row = "A", Number = "1" },
                new() { Section = "VIP",     Row = "A", Number = "2" },
                new() { Section = "General", Row = "B", Number = "10" }
            ]
        };

        var venue2 = new Venue
        {
            Name = "Alexandria Workshop Room",
            City = "Alexandria",
            Address = "Corniche Road, Smouha",
            Seats =
            [
                new() { Section = "Front", Row = "1", Number = "1" },
                new() { Section = "Front", Row = "1", Number = "2" }
            ]
        };

        var conf = new Event
        {
            VenueId = venue1.Id,
            Name = "Conf 2026",
            StartsAt = DateTime.UtcNow.AddDays(14),
            EventSeats = venue1.Seats
                .Select(s => new EventSeat
                {
                    Seat = s,
                    Price = s.Section == "VIP" ? 500m : 150m,
                    Status = SeatStatus.Available
                })
                .ToList()
        };

        var workshop = new Event
        {
            VenueId = venue2.Id,
            Name = "Microservices Architecture Workshop",
            StartsAt = DateTime.UtcNow.AddDays(30),
            EventSeats = venue2.Seats
                .Select(s => new EventSeat { Seat = s, Price = 300m, Status = SeatStatus.Available })
                .ToList()
        };

        context.Events.AddRange(conf, workshop);   // venues and seats are saved through the relationships
        await context.SaveChangesAsync();
    }

}