using System;
using System.Globalization;
using System.IO;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BrooklynPearlManagement.Data;
using BrooklynPearlManagement.Services;

namespace BrooklynPearlManagement.Controllers;

[Authorize(Policy = "CanViewReports")]
public class ReportsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly ReportService _reportService;
    private readonly OccupancyService _occupancyService;

    public ReportsController(
        ApplicationDbContext context,
        ReportService reportService,
        OccupancyService occupancyService)
    {
        _context = context;
        _reportService = reportService;
        _occupancyService = occupancyService;
    }

    // GET: Reports
    public IActionResult Index()
    {
        return View();
    }

    // GET: Reports/Daily?date=YYYY-MM-DD
    public async Task<IActionResult> Daily(DateTime? date)
    {
        var reportDate = date ?? DateTime.Today;
        var report = await _reportService.GenerateDailyReportAsync(reportDate);

        ViewData["ReportDate"] = reportDate.ToString("yyyy-MM-dd");
        ViewData["HasReport"] = true;

        return View(report);
    }

    // GET: Reports/Monthly?year=YYYY&month=MM
    public async Task<IActionResult> Monthly(int? year, int? month)
    {
        var today = DateTime.Today;
        var reportYear = year ?? today.Year;
        var reportMonth = month ?? today.Month;

        // Clamp values to valid ranges.
        if (reportYear < 1) reportYear = today.Year;
        if (reportMonth < 1) reportMonth = 1;
        if (reportMonth > 12) reportMonth = 12;

        var report = await _reportService.GenerateMonthlyReportAsync(reportYear, reportMonth);

        ViewData["ReportYear"] = reportYear;
        ViewData["ReportMonth"] = reportMonth;
        ViewData["MonthName"] = CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(reportMonth);
        ViewData["HasReport"] = true;

        return View(report);
    }

    // GET: Reports/Occupancy?date=YYYY-MM-DD&time=HH:mm
    public async Task<IActionResult> Occupancy(DateTime? date, string? time)
    {
        var reportDate = date ?? DateTime.Today;
        var reportTime = string.IsNullOrWhiteSpace(time) ? new TimeSpan(12, 0, 0) : TimeSpan.Parse(time);
        var dateTime = reportDate.Date + reportTime;

        var occupancy = await _occupancyService.CalculateOccupancyAtAsync(dateTime);

        ViewData["OccupancyDate"] = reportDate.ToString("yyyy-MM-dd");
        ViewData["OccupancyTime"] = reportTime.ToString(@"hh\:mm");
        ViewData["HasReport"] = true;

        return View(occupancy);
    }

    // GET: Reports/ExportDaily?date=YYYY-MM-DD — CSV export of the daily report
    public async Task<IActionResult> ExportDaily(DateTime? date)
    {
        var reportDate = date ?? DateTime.Today;
        var report = await _reportService.GenerateDailyReportAsync(reportDate);

        var csv = new StringBuilder();
        csv.AppendLine("Date,Total Reservations,Total Expected Guests,Pending,Confirmed,Checked In,Seated,Completed,Cancelled,No Show");
        csv.AppendLine(EscapeCsv(reportDate.ToString("yyyy-MM-dd")) + "," +
            report.TotalReservations + "," +
            report.TotalExpectedGuests + "," +
            report.PendingReservations + "," +
            report.ConfirmedReservations + "," +
            report.CheckedInReservations + "," +
            report.SeatedReservations + "," +
            report.CompletedReservations + "," +
            report.CancelledReservations + "," +
            report.NoShowReservations);

        csv.AppendLine();
        csv.AppendLine("Occupancy Metric,Value");
        csv.AppendLine("Total Active Tables," + report.Occupancy.TotalActiveTables);
        csv.AppendLine("Peak Occupied Tables," + report.Occupancy.PeakOccupiedTables);
        csv.AppendLine("Peak Occupancy Percent," + report.Occupancy.PeakOccupancyPercent);
        foreach (var sample in report.Occupancy.TimeSamples)
        {
            csv.AppendLine($"Occupancy {sample.Time:hh\\:mm}," + sample.OccupancyPercent);
        }

        var fileName = $"DailyReport_{reportDate:yyyyMMdd}.csv";
        var bytes = Encoding.UTF8.GetBytes(csv.ToString());

        return File(bytes, "text/csv", fileName);
    }

    private static string EscapeCsv(string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return string.Empty;
        }

        // RFC 4180: wrap in quotes if value contains comma, quote, or line break.
        bool needsQuoting = value.Contains(',') || value.Contains('"') || value.Contains("\n") || value.Contains("\r");
        if (!needsQuoting)
        {
            return value;
        }

        var escaped = value.Replace("\"", "\"\"");
        return $"\"{escaped}\"";
    }
}
