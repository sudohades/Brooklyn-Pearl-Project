using BrooklynPearlManagement.Data;
using BrooklynPearlManagement.Models;
using BrooklynPearlManagement.Services;
using Microsoft.EntityFrameworkCore;

namespace BrooklynPearlManagement.Tests;

public class ReservationServiceTests
{
    private static ApplicationDbContext CreateContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        return new ApplicationDbContext(options);
    }

    [Fact]
    public async Task CreateAsync_ShouldForceBusinessRules_ForCapacityAndConflicts()
    {
        await using var context = CreateContext(Guid.NewGuid().ToString("N"));

        var guest = new Guest
        {
            FirstName = "Ada",
            LastName = "Lovelace",
            PhoneNumber = "0712345678",
            Email = "ada@example.com",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var table = new DiningTable
        {
            TableNumber = "A1",
            Capacity = 4,
            IsActive = true
        };

        context.Guests.Add(guest);
        context.DiningTables.Add(table);
        await context.SaveChangesAsync();

        var service = new ReservationService(context);
        var start = DateTime.UtcNow.Date.AddHours(18);

        var capacityFailure = await service.CreateAsync(
            guest.GuestId,
            table.TableId,
            start,
            partySize: 6,
            status: ReservationStatus.Pending);

        Assert.False(capacityFailure.Success);
        Assert.Contains("exceeds table capacity", capacityFailure.ErrorMessage, StringComparison.OrdinalIgnoreCase);

        var firstReservation = await service.CreateAsync(
            guest.GuestId,
            table.TableId,
            start,
            partySize: 2,
            status: ReservationStatus.Pending);

        Assert.True(firstReservation.Success);
        Assert.NotNull(firstReservation.Reservation);

        var overlap = await service.CreateAsync(
            guest.GuestId,
            table.TableId,
            start.AddMinutes(30),
            partySize: 2,
            status: ReservationStatus.Pending);

        Assert.False(overlap.Success);
        Assert.Contains("overlapping", overlap.ErrorMessage, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task UpdateStatusAsync_ShouldRejectInvalidTransitions_AndAllowValidOnes()
    {
        await using var context = CreateContext(Guid.NewGuid().ToString("N"));

        var guest = new Guest
        {
            FirstName = "Grace",
            LastName = "Hopper",
            PhoneNumber = "0799999999",
            Email = "grace@example.com",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var table = new DiningTable
        {
            TableNumber = "B2",
            Capacity = 2,
            IsActive = true
        };

        var reservation = new Reservation
        {
            Guest = guest,
            Table = table,
            StartDateTime = DateTime.UtcNow.Date.AddHours(12),
            EndDateTime = DateTime.UtcNow.Date.AddHours(14),
            PartySize = 2,
            Status = ReservationStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        context.Reservations.Add(reservation);
        await context.SaveChangesAsync();

        var service = new ReservationService(context);

        var invalid = await service.UpdateStatusAsync(
            reservation.ReservationId,
            ReservationStatus.Completed);

        Assert.False(invalid.Success);
        Assert.Contains("Invalid status transition", invalid.ErrorMessage, StringComparison.OrdinalIgnoreCase);

        var valid = await service.UpdateStatusAsync(
            reservation.ReservationId,
            ReservationStatus.Confirmed);

        Assert.True(valid.Success);

        var updated = await context.Reservations.FindAsync(reservation.ReservationId);
        Assert.NotNull(updated);
        Assert.Equal(ReservationStatus.Confirmed, updated!.Status);
    }
}
