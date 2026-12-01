using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using BrooklynPearlManagement.Data;
using BrooklynPearlManagement.Models;

namespace BrooklynPearlManagement.Services;

/// <summary>
/// Calculates table occupancy for a selected date and time.
///
/// Occupancy is defined as point-in-time occupancy:
///   Occupancy (%) = (Occupied Active Tables / Total Active Tables) * 100
///
/// An "occupied" table is an active table with a qualifying (non-terminal)
/// reservation overlapping the selected time. This is distinct from daily or
/// monthly utilization metrics, which are handled by the report service.
/// </summary>
public class OccupancyService
{
    private readonly ApplicationDbContext _context;

    /// <summary>
    /// Statuses that occupy or hold a table at a point in time.
    /// Cancelled and NoShow are terminal and do NOT count as occupied.
    /// </summary>
    private static readonly HashSet<ReservationStatus> OccupyingStatuses = new()
    {
        ReservationStatus.Pending,
        ReservationStatus.Confirmed,
        ReservationStatus.CheckedIn,
        ReservationStatus.Seated,
        ReservationStatus.Completed
    };

    public OccupancyService(ApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Calculates occupancy for a specific date and time.
    ///
    /// A reservation occupies time T if StartDateTime <= T AND EndDateTime > T.
    /// Only non-terminal reservations (Pending, Confirmed, CheckedIn, Seated, Completed)
    /// count as occupied. Cancelled and NoShow reservations do not count.
    /// </summary>
    public async Task<OccupancyResult> CalculateOccupancyAtAsync(DateTime dateTime)
    {
        var totalActiveTables = await _context.DiningTables
            .CountAsync(t => t.IsActive);

        var occupiedTables = await _context.DiningTables
            .Where(t => t.IsActive)
            .Where(t => t.Reservations.Any(r =>
                OccupyingStatuses.Contains(r.Status) &&
                r.StartDateTime <= dateTime &&
                r.EndDateTime > dateTime))
            .CountAsync();

        var occupancyPercent = totalActiveTables > 0
            ? (double)occupiedTables / totalActiveTables * 100.0
            : 0.0;

        return new OccupancyResult
        {
            DateTime = dateTime,
            TotalActiveTables = totalActiveTables,
            OccupiedTables = occupiedTables,
            OccupancyPercent = Math.Round(occupancyPercent, 2)
        };
    }
}

/// <summary>
/// Result of an occupancy calculation.
/// </summary>
public class OccupancyResult
{
    public DateTime DateTime { get; set; }
    public int TotalActiveTables { get; set; }
    public int OccupiedTables { get; set; }
    public double OccupancyPercent { get; set; }
}
