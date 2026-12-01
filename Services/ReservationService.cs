using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using BrooklynPearlManagement.Data;
using BrooklynPearlManagement.Models;

namespace BrooklynPearlManagement.Services;

/// <summary>
/// Business logic for reservation management.
///
/// Encapsulates reservation creation, updates, cancellation, check-in,
/// conflict detection, and status transitions. Kept out of controllers
/// so the same rules can be reused across the application.
/// </summary>
public class ReservationService
{
    private readonly ApplicationDbContext _context;

    public ReservationService(ApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Fixed reservation duration: exactly two hours.
    /// </summary>
    public static readonly TimeSpan ReservationDuration = TimeSpan.FromHours(2);

    /// <summary>
    /// Statuses that occupy or hold a table and therefore block new reservations.
    /// Cancelled and NoShow are terminal and do NOT block.
    /// </summary>
    private static readonly HashSet<ReservationStatus> BlockingStatuses = new()
    {
        ReservationStatus.Pending,
        ReservationStatus.Confirmed,
        ReservationStatus.CheckedIn,
        ReservationStatus.Seated,
        ReservationStatus.Completed
    };

    /// <summary>
    /// Determines whether a status transition is valid.
    /// Cancelled and NoShow are terminal outcomes.
    /// </summary>
    public static bool CanTransitionTo(ReservationStatus current, ReservationStatus next)
    {
        // Terminal statuses cannot transition to anything.
        if (current == ReservationStatus.Cancelled || current == ReservationStatus.NoShow)
        {
            return false;
        }

        // Same status is allowed (idempotent).
        if (current == next)
        {
            return true;
        }

        return next switch
        {
            ReservationStatus.Pending => current == ReservationStatus.Confirmed,
            ReservationStatus.Confirmed => current is ReservationStatus.Pending,
            ReservationStatus.CheckedIn => current == ReservationStatus.Confirmed,
            ReservationStatus.Seated => current is ReservationStatus.CheckedIn or ReservationStatus.Confirmed,
            ReservationStatus.Completed => current is ReservationStatus.CheckedIn or ReservationStatus.Seated or ReservationStatus.Confirmed,
            ReservationStatus.Cancelled => true, // any active reservation can be cancelled
            ReservationStatus.NoShow => current is ReservationStatus.Pending or ReservationStatus.Confirmed,
            _ => false
        };
    }

    /// <summary>
    /// Checks whether a new or updated reservation would conflict with an existing
    /// reservation on the same table with overlapping time intervals.
    ///
    /// Overlap condition: NewStart < ExistingEnd AND NewEnd > ExistingStart
    ///
    /// excludeReservationId is used when editing so a reservation does not
    /// conflict with itself.
    /// </summary>
    public async Task<bool> HasConflictAsync(
        int tableId,
        DateTime startDateTime,
        DateTime endDateTime,
        int? excludeReservationId = null)
    {
        var query = _context.Reservations
            .Where(r => r.TableId == tableId)
            .Where(r => BlockingStatuses.Contains(r.Status))
            .Where(r => r.StartDateTime < endDateTime && r.EndDateTime > startDateTime);

        if (excludeReservationId.HasValue)
        {
            query = query.Where(r => r.ReservationId != excludeReservationId.Value);
        }

        return await query.AnyAsync();
    }

    /// <summary>
    /// Creates a new reservation. End date-time is calculated automatically
    /// as StartDateTime + 2 hours (fixed duration, BR-03).
    /// </summary>
    public async Task<(bool Success, Reservation? Reservation, string? ErrorMessage)> CreateAsync(
        int guestId,
        int tableId,
        DateTime startDateTime,
        int partySize,
        ReservationStatus status = ReservationStatus.Pending)
    {
        var guest = await _context.Guests.FindAsync(guestId);
        if (guest == null || !guest.IsActive)
        {
            return (false, null, "Guest does not exist or is inactive.");
        }

        var table = await _context.DiningTables.FindAsync(tableId);
        if (table == null || !table.IsActive)
        {
            return (false, null, "Table does not exist or is inactive.");
        }

        // BR-02: party size must be positive and within table capacity.
        if (partySize <= 0)
        {
            return (false, null, "Party size must be greater than zero.");
        }

        if (partySize > table.Capacity)
        {
            return (false, null,
                $"Party size ({partySize}) exceeds table capacity ({table.Capacity}).");
        }

        var endDateTime = startDateTime.Add(ReservationDuration);

        // BR-04: conflict detection.
        if (await HasConflictAsync(tableId, startDateTime, endDateTime))
        {
            return (false, null,
                "The table already has a reservation overlapping this time.");
        }

        var reservation = new Reservation
        {
            GuestId = guestId,
            TableId = tableId,
            StartDateTime = startDateTime,
            EndDateTime = endDateTime,
            PartySize = partySize,
            Status = status,
            CreatedAt = DateTime.UtcNow
        };

        _context.Reservations.Add(reservation);
        await _context.SaveChangesAsync();

        return (true, reservation, null);
    }

    /// <summary>
    /// Updates an existing reservation. Re-runs capacity and conflict checks
    /// (excluding the reservation itself).
    /// </summary>
    public async Task<(bool Success, Reservation? Reservation, string? ErrorMessage)> UpdateAsync(
        int reservationId,
        int? guestId,
        int? tableId,
        DateTime? startDateTime,
        int? partySize)
    {
        var reservation = await _context.Reservations
            .Include(r => r.Guest)
            .Include(r => r.Table)
            .FirstOrDefaultAsync(r => r.ReservationId == reservationId);

        if (reservation == null)
        {
            return (false, null, "Reservation not found.");
        }

        // Terminal statuses cannot be edited.
        if (reservation.Status == ReservationStatus.Cancelled ||
            reservation.Status == ReservationStatus.NoShow)
        {
            return (false, null,
                $"Cannot edit a {reservation.Status} reservation.");
        }

        int effectiveGuestId = guestId ?? reservation.GuestId;
        int effectiveTableId = tableId ?? reservation.TableId;
        DateTime effectiveStart = startDateTime ?? reservation.StartDateTime;
        int effectivePartySize = partySize ?? reservation.PartySize;
        DateTime effectiveEnd = effectiveStart.Add(ReservationDuration);

        var guest = await _context.Guests.FindAsync(effectiveGuestId);
        if (guest == null || !guest.IsActive)
        {
            return (false, null, "Guest does not exist or is inactive.");
        }

        var table = await _context.DiningTables.FindAsync(effectiveTableId);
        if (table == null || !table.IsActive)
        {
            return (false, null, "Table does not exist or is inactive.");
        }

        // BR-02: capacity check.
        if (effectivePartySize <= 0)
        {
            return (false, null, "Party size must be greater than zero.");
        }

        if (effectivePartySize > table.Capacity)
        {
            return (false, null,
                $"Party size ({effectivePartySize}) exceeds table capacity ({table.Capacity}).");
        }

        // BR-04: conflict check, excluding this reservation.
        if (await HasConflictAsync(effectiveTableId, effectiveStart, effectiveEnd, reservationId))
        {
            return (false, null,
                "The table already has a reservation overlapping this time.");
        }

        reservation.GuestId = effectiveGuestId;
        reservation.TableId = effectiveTableId;
        reservation.StartDateTime = effectiveStart;
        reservation.EndDateTime = effectiveEnd;
        reservation.PartySize = effectivePartySize;

        await _context.SaveChangesAsync();

        return (true, reservation, null);
    }

    /// <summary>
    /// Cancels a reservation. Cancelled is a terminal status.
    /// </summary>
    public async Task<(bool Success, string? ErrorMessage)> CancelAsync(int reservationId)
    {
        var reservation = await _context.Reservations.FindAsync(reservationId);
        if (reservation == null)
        {
            return (false, "Reservation not found.");
        }

        if (!CanTransitionTo(reservation.Status, ReservationStatus.Cancelled))
        {
            return (false, $"Cannot cancel a {reservation.Status} reservation.");
        }

        reservation.Status = ReservationStatus.Cancelled;
        await _context.SaveChangesAsync();

        return (true, null);
    }

    /// <summary>
    /// Checks in a guest. Transition: Confirmed -> CheckedIn.
    /// </summary>
    public async Task<(bool Success, string? ErrorMessage)> CheckInAsync(int reservationId)
    {
        var reservation = await _context.Reservations.FindAsync(reservationId);
        if (reservation == null)
        {
            return (false, "Reservation not found.");
        }

        if (!CanTransitionTo(reservation.Status, ReservationStatus.CheckedIn))
        {
            return (false, $"Cannot check in a {reservation.Status} reservation.");
        }

        reservation.Status = ReservationStatus.CheckedIn;
        await _context.SaveChangesAsync();

        return (true, null);
    }

    /// <summary>
    /// Updates a reservation's status with transition validation.
    /// </summary>
    public async Task<(bool Success, string? ErrorMessage)> UpdateStatusAsync(
        int reservationId,
        ReservationStatus newStatus)
    {
        var reservation = await _context.Reservations.FindAsync(reservationId);
        if (reservation == null)
        {
            return (false, "Reservation not found.");
        }

        if (!CanTransitionTo(reservation.Status, newStatus))
        {
            return (false,
                $"Invalid status transition from {reservation.Status} to {newStatus}.");
        }

        reservation.Status = newStatus;
        await _context.SaveChangesAsync();

        return (true, null);
    }

    /// <summary>
    /// Retrieves reservations with optional guest/table filters and date range.
    /// </summary>
    public async Task<List<Reservation>> GetReservationsAsync(
        int? guestId = null,
        int? tableId = null,
        DateTime? fromDate = null,
        DateTime? toDate = null,
        ReservationStatus? status = null)
    {
        var query = _context.Reservations
            .Include(r => r.Guest)
            .Include(r => r.Table)
            .AsQueryable();

        if (guestId.HasValue)
        {
            query = query.Where(r => r.GuestId == guestId.Value);
        }

        if (tableId.HasValue)
        {
            query = query.Where(r => r.TableId == tableId.Value);
        }

        if (fromDate.HasValue)
        {
            query = query.Where(r => r.StartDateTime >= fromDate.Value);
        }

        if (toDate.HasValue)
        {
            query = query.Where(r => r.StartDateTime < toDate.Value);
        }

        if (status.HasValue)
        {
            query = query.Where(r => r.Status == status.Value);
        }

        return await query.OrderBy(r => r.StartDateTime).ToListAsync();
    }

    /// <summary>
    /// Returns the IDs of tables that currently have active (non-terminal)
    /// reservations and are therefore taken/unavailable.
    /// </summary>
    public async Task<List<int>> GetTakenTableIdsAsync()
    {
        return await _context.Reservations
            .Where(r => BlockingStatuses.Contains(r.Status))
            .Select(r => r.TableId)
            .Distinct()
            .ToListAsync();
    }
}
