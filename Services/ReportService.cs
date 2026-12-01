using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using BrooklynPearlManagement.Data;
using BrooklynPearlManagement.Models;

namespace BrooklynPearlManagement.Services;

/// <summary>
/// Generates daily and monthly operational reports using LINQ and
/// Entity Framework Core queries for data aggregation.
/// </summary>
public class ReportService
{
    private readonly ApplicationDbContext _context;

    public ReportService(ApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Generates a daily report for the selected date.
    /// </summary>
    public async Task<DailyReport> GenerateDailyReportAsync(DateTime date)
    {
        var startOfDay = date.Date;
        var endOfDay = startOfDay.AddDays(1);

        var reservations = await _context.Reservations
            .Include(r => r.Guest)
            .Include(r => r.Table)
            .Where(r => r.StartDateTime >= startOfDay && r.StartDateTime < endOfDay)
            .ToListAsync();

        var totalReservations = reservations.Count;
        var totalExpectedGuests = reservations.Sum(r => r.PartySize);

        var countsByStatus = reservations
            .GroupBy(r => r.Status)
            .ToDictionary(g => g.Key, g => g.Count());

        var occupancy = await CalculateOccupancyForDayAsync(date);

        return new DailyReport
        {
            Date = date,
            TotalReservations = totalReservations,
            TotalExpectedGuests = totalExpectedGuests,
            PendingReservations = GetCount(countsByStatus, ReservationStatus.Pending),
            ConfirmedReservations = GetCount(countsByStatus, ReservationStatus.Confirmed),
            CheckedInReservations = GetCount(countsByStatus, ReservationStatus.CheckedIn),
            SeatedReservations = GetCount(countsByStatus, ReservationStatus.Seated),
            CompletedReservations = GetCount(countsByStatus, ReservationStatus.Completed),
            CancelledReservations = GetCount(countsByStatus, ReservationStatus.Cancelled),
            NoShowReservations = GetCount(countsByStatus, ReservationStatus.NoShow),
            Occupancy = occupancy
        };
    }

    /// <summary>
    /// Generates a monthly report for the selected year and month.
    /// </summary>
    public async Task<MonthlyReport> GenerateMonthlyReportAsync(int year, int month)
    {
        var startOfMonth = new DateTime(year, month, 1);
        var endOfMonth = startOfMonth.AddMonths(1);

        var reservations = await _context.Reservations
            .Include(r => r.Guest)
            .Include(r => r.Table)
            .Where(r => r.StartDateTime >= startOfMonth && r.StartDateTime < endOfMonth)
            .ToListAsync();

        var totalReservations = reservations.Count;
        var totalExpectedGuests = reservations.Sum(r => r.PartySize);
        var averagePartySize = totalReservations > 0
            ? Math.Round((double)totalExpectedGuests / totalReservations, 2)
            : 0.0;

        var countsByStatus = reservations
            .GroupBy(r => r.Status)
            .ToDictionary(g => g.Key, g => g.Count());

        // Daily reservation distribution for each day of the month.
        var dailyDistribution = reservations
            .GroupBy(r => r.StartDateTime.Date)
            .OrderBy(g => g.Key)
            .Select(g => new DailyDistribution
            {
                Date = g.Key,
                ReservationCount = g.Count()
            })
            .ToList();

        // Fill in all days of the month (including days with zero reservations).
        var allDays = new List<DailyDistribution>();
        for (var day = startOfMonth; day < endOfMonth; day = day.AddDays(1))
        {
            var existing = dailyDistribution.FirstOrDefault(d => d.Date == day);
            allDays.Add(new DailyDistribution
            {
                Date = day,
                ReservationCount = existing?.ReservationCount ?? 0
            });
        }

        return new MonthlyReport
        {
            Year = year,
            Month = month,
            TotalReservations = totalReservations,
            TotalExpectedGuests = totalExpectedGuests,
            AveragePartySize = averagePartySize,
            CountsByStatus = countsByStatus,
            DailyDistribution = allDays
        };
    }

    private async Task<OccupancySnapshot> CalculateOccupancyForDayAsync(DateTime date)
    {
        // Sample occupancy at three representative times during the day.
        var samples = new[]
        {
            new TimeSpan(10, 0, 0),
            new TimeSpan(13, 0, 0),
            new TimeSpan(19, 0, 0)
        };

        var totalActiveTables = await _context.DiningTables.CountAsync(t => t.IsActive);

        var timeSamples = new List<TimeSample>();
        foreach (var sampleTime in samples)
        {
            var sampleDateTime = date.Date + sampleTime;
            var occupied = await _context.DiningTables
                .Where(t => t.IsActive)
                .Where(t => t.Reservations.Any(r =>
                    new HashSet<ReservationStatus>
                    {
                        ReservationStatus.Pending,
                        ReservationStatus.Confirmed,
                        ReservationStatus.CheckedIn,
                        ReservationStatus.Seated,
                        ReservationStatus.Completed
                    }.Contains(r.Status) &&
                    r.StartDateTime <= sampleDateTime &&
                    r.EndDateTime > sampleDateTime))
                .CountAsync();

            var percent = totalActiveTables > 0
                ? Math.Round((double)occupied / totalActiveTables * 100.0, 2)
                : 0.0;

            timeSamples.Add(new TimeSample
            {
                Time = sampleTime,
                OccupiedTables = occupied,
                OccupancyPercent = percent
            });
        }

        var peak = timeSamples.OrderByDescending(t => t.OccupancyPercent).FirstOrDefault();

        return new OccupancySnapshot
        {
            TotalActiveTables = totalActiveTables,
            PeakOccupiedTables = peak?.OccupiedTables ?? 0,
            PeakOccupancyPercent = peak?.OccupancyPercent ?? 0.0,
            PeakTime = peak?.Time ?? TimeSpan.Zero,
            TimeSamples = timeSamples
        };
    }

    private static int GetCount(Dictionary<ReservationStatus, int> counts, ReservationStatus status)
    {
        return counts.TryGetValue(status, out var count) ? count : 0;
    }
}

/// <summary>
/// Daily report data.
/// </summary>
public class DailyReport
{
    public DateTime Date { get; set; }
    public int TotalReservations { get; set; }
    public int TotalExpectedGuests { get; set; }
    public int PendingReservations { get; set; }
    public int ConfirmedReservations { get; set; }
    public int CheckedInReservations { get; set; }
    public int SeatedReservations { get; set; }
    public int CompletedReservations { get; set; }
    public int CancelledReservations { get; set; }
    public int NoShowReservations { get; set; }
    public OccupancySnapshot Occupancy { get; set; } = new();
}

/// <summary>
/// Monthly report data.
/// </summary>
public class MonthlyReport
{
    public int Year { get; set; }
    public int Month { get; set; }
    public int TotalReservations { get; set; }
    public int TotalExpectedGuests { get; set; }
    public double AveragePartySize { get; set; }
    public Dictionary<ReservationStatus, int> CountsByStatus { get; set; } = new();
    public List<DailyDistribution> DailyDistribution { get; set; } = new();
}

/// <summary>
/// Daily reservation distribution entry.
/// </summary>
public class DailyDistribution
{
    public DateTime Date { get; set; }
    public int ReservationCount { get; set; }
}

/// <summary>
/// Occupancy snapshot for a report.
/// </summary>
public class OccupancySnapshot
{
    public int TotalActiveTables { get; set; }
    public int PeakOccupiedTables { get; set; }
    public double PeakOccupancyPercent { get; set; }
    public TimeSpan PeakTime { get; set; }
    public List<TimeSample> TimeSamples { get; set; } = new();
}

/// <summary>
/// Occupancy sample at a specific time of day.
/// </summary>
public class TimeSample
{
    public TimeSpan Time { get; set; }
    public int OccupiedTables { get; set; }
    public double OccupancyPercent { get; set; }
}
