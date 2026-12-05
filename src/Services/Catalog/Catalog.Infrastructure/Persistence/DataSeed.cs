using Catalog.Domain.Events;
using Catalog.Domain.Events.Enums;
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

        if (await context.Events.AnyAsync())
            return;

        // 1. Physical seats, created once per venue
        var venue1Seats = new List<Seat>
        {
            new() { Id = Guid.NewGuid(), Section = "VIP",     Row = "A",  Number = "1" },
            new() { Id = Guid.NewGuid(), Section = "VIP",     Row = "A",  Number = "2" },
            new() { Id = Guid.NewGuid(), Section = "General", Row = "B",  Number = "10" }
        };

        var venue2Seats = new List<Seat>
        {
            new() { Id = Guid.NewGuid(), Section = "Front", Row = "1", Number = "1" },
            new() { Id = Guid.NewGuid(), Section = "Front", Row = "1", Number = "2" }
        };

        var venue1 = new Venue { Id = Guid.NewGuid(), Name = "Venue 1", Seats = venue1Seats };
        var venue2 = new Venue { Id = Guid.NewGuid(), Name = "Venue 2", Seats = venue2Seats };

        // 2. Events, with one EventSeat per physical seat
        var events = new List<Event>
        {
            new()
            {
                Id = Guid.NewGuid(),
                VenueId = venue1.Id,
                Name = "Conf 2026",
                StartsAt = DateTime.UtcNow.AddDays(14),
                EventSeats =
                [
                    new EventSeat { Id = Guid.NewGuid(), SeatId = venue1Seats[0].Id, Price = 500m, Status = SeatStatus.Available },
                    new EventSeat { Id = Guid.NewGuid(), SeatId = venue1Seats[1].Id, Price = 500m, Status = SeatStatus.Available },
                    new EventSeat { Id = Guid.NewGuid(), SeatId = venue1Seats[2].Id, Price = 150m, Status = SeatStatus.Available }
                ]
            },
            new()
            {
                Id = Guid.NewGuid(),
                VenueId = venue2.Id,
                Name = "Microservices Architecture Workshop",
                StartsAt = DateTime.UtcNow.AddDays(30),
                EventSeats =
                [
                    new EventSeat { Id = Guid.NewGuid(), SeatId = venue2Seats[0].Id, Price = 300m, Status = SeatStatus.Available },
                    new EventSeat { Id = Guid.NewGuid(), SeatId = venue2Seats[1].Id, Price = 300m, Status = SeatStatus.Available }
                ]
            }
        };

        context.Venues.AddRange(venue1, venue2);
        context.Events.AddRange(events);
        await context.SaveChangesAsync();
    }

}