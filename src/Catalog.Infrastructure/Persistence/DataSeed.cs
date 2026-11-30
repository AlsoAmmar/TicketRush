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

        var venue1Id = Guid.NewGuid();
        var venue2Id = Guid.NewGuid();

        var sampleEvents = new List<Event>
        {
            new()
            {
                Id = Guid.NewGuid(),
                VenueId = venue1Id,
                Name = "Conf 2026",
                StartsAt = DateTime.UtcNow.AddDays(14),
                Seats =
                [
                    new Seat { Id = Guid.NewGuid(), VenueId = venue1Id, Section = "VIP", Row = "A", Number = "1" },
                    new Seat { Id = Guid.NewGuid(), VenueId = venue1Id, Section = "VIP", Row = "A", Number = "2" },
                    new Seat { Id = Guid.NewGuid(), VenueId = venue1Id, Section = "General", Row = "B", Number = "10" }
                ]
            },
            new()
            {
                Id = Guid.NewGuid(),
                VenueId = venue2Id,
                Name = "Microservices Architecture Workshop",
                StartsAt = DateTime.UtcNow.AddDays(30),
                Seats =
                [
                    new Seat { Id = Guid.NewGuid(), VenueId = venue2Id, Section = "Front", Row = "1", Number = "1" },
                    new Seat { Id = Guid.NewGuid(), VenueId = venue2Id, Section = "Front", Row = "1", Number = "2" }
                ]
            }
        };

        await context.Events.AddRangeAsync(sampleEvents);
        await context.SaveChangesAsync();
    }
}