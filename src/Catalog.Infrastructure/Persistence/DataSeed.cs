using Catalog.Domain.Events;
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

        var venue1 = new Venue { Id = Guid.NewGuid(), Name = "Cairo International Convention Center" };
        var venue2 = new Venue { Id = Guid.NewGuid(), Name = "Alexandria Opera House" };

        await context.Venues.AddRangeAsync(venue1, venue2);

        var sampleEvents = new List<Event>
        {
            new()
            {
                Id = Guid.NewGuid(),
                VenueId = venue1.Id,
                Name = "Conf 2026",
                StartsAt = DateTime.UtcNow.AddDays(14),
                Seats =
                [
                    new Seat { Id = Guid.NewGuid(), VenueId = venue1.Id, Section = "VIP", Row = "A", Number = "1" },
                    new Seat { Id = Guid.NewGuid(), VenueId = venue1.Id, Section = "VIP", Row = "A", Number = "2" },
                    new Seat { Id = Guid.NewGuid(), VenueId = venue1.Id, Section = "General", Row = "B", Number = "10" }
                ]
            },
            new()
            {
                Id = Guid.NewGuid(),
                VenueId = venue2.Id,
                Name = "Microservices Architecture Workshop",
                StartsAt = DateTime.UtcNow.AddDays(30),
                Seats =
                [
                    new Seat { Id = Guid.NewGuid(), VenueId = venue2.Id, Section = "Front", Row = "1", Number = "1" },
                    new Seat { Id = Guid.NewGuid(), VenueId = venue2.Id, Section = "Front", Row = "1", Number = "2" }
                ]
            }
        };

        await context.Events.AddRangeAsync(sampleEvents);

        await context.SaveChangesAsync();
    }

}