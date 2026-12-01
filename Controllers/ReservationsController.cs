using System;
using System.Linq;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BrooklynPearlManagement.Data;
using BrooklynPearlManagement.Models;
using BrooklynPearlManagement.Services;
using BrooklynPearlManagement.ViewModels;

namespace BrooklynPearlManagement.Controllers;

[Authorize(Policy = "CanManageReservations")]
public class ReservationsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly ReservationService _reservationService;

    public ReservationsController(ApplicationDbContext context, ReservationService reservationService)
    {
        _context = context;
        _reservationService = reservationService;
    }

    // GET: Reservations — listing with filters (open to guests for availability)
    [AllowAnonymous]
    public async Task<IActionResult> Index(
        string? searchTerm,
        DateTime? fromDate,
        DateTime? toDate,
        int? guestId,
        int? tableId,
        ReservationStatus? status)
    {
        var reservations = await _reservationService.GetReservationsAsync(
            guestId, tableId, fromDate, toDate, status);

        // Optional text search across guest name and table number.
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim();
            reservations = reservations.Where(r =>
                r.Guest.FirstName.Contains(term) ||
                r.Guest.LastName.Contains(term) ||
                r.Table.TableNumber.Contains(term)).ToList();
        }

        var model = new ReservationViewModel
        {
            SearchTerm = searchTerm,
            FromDate = fromDate,
            ToDate = toDate,
            FilterGuestId = guestId,
            FilterTableId = tableId,
            FilterStatus = status
        };

        ViewData["Reservations"] = reservations;
        ViewData["Guests"] = await _context.Guests.Where(g => g.IsActive).OrderBy(g => g.LastName).ToListAsync();
        ViewData["Tables"] = await _context.DiningTables.Where(t => t.IsActive).OrderBy(t => t.TableNumber).ToListAsync();
        ViewData["Statuses"] = Enum.GetValues<ReservationStatus>();

        // Table availability for staff/public view uses the real active table count.
        var totalActiveTables = await _context.DiningTables.CountAsync(t => t.IsActive);
        var takenTableIds = await _reservationService.GetTakenTableIdsAsync();
        ViewData["TotalTableCapacity"] = totalActiveTables;
        ViewData["TakenTableIds"] = takenTableIds;
        ViewData["AvailableTableCount"] = Math.Max(0, totalActiveTables - takenTableIds.Count);

        // Authorization flags for the view.
        ViewData["CanManageReservations"] = User.IsInRole("Receptionist") ||
            User.IsInRole("Restaurant Staff") ||
            User.IsInRole("Manager");
        ViewData["IsAuthenticated"] = User.Identity?.IsAuthenticated == true;

        return View(model);
    }

    // GET: Reservations/Details/5 — reservation details (authorized users only)
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var reservation = await _context.Reservations
            .Include(r => r.Guest)
            .Include(r => r.Table)
            .FirstOrDefaultAsync(r => r.ReservationId == id);

        if (reservation == null)
        {
            return NotFound();
        }

        return View(reservation);
    }

    // GET: Reservations/Create — booking form (open to guests)
    [AllowAnonymous]
    public IActionResult Create()
    {
        ViewData["Tables"] = _context.DiningTables.Where(t => t.IsActive).OrderBy(t => t.TableNumber).ToList();
        ViewData["Statuses"] = Enum.GetValues<ReservationStatus>();

        return View(new ReservationViewModel
        {
            ReservationDate = DateTime.Today,
            StartTime = new TimeSpan(10, 0, 0),
            PartySize = 1,
            Status = ReservationStatus.Pending
        });
    }

    // POST: Reservations/Create — submit reservation (open to guests)
    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ReservationViewModel model)
    {
        if (!User.Identity?.IsAuthenticated == true)
        {
            if (string.IsNullOrWhiteSpace(model.GuestFirstName))
                ModelState.AddModelError(nameof(model.GuestFirstName), "First name is required.");
            if (string.IsNullOrWhiteSpace(model.GuestLastName))
                ModelState.AddModelError(nameof(model.GuestLastName), "Last name is required.");
            if (string.IsNullOrWhiteSpace(model.GuestPhoneNumber))
                ModelState.AddModelError(nameof(model.GuestPhoneNumber), "Phone number is required.");
        }

        if (!ModelState.IsValid)
        {
            ViewData["Tables"] = _context.DiningTables.Where(t => t.IsActive).OrderBy(t => t.TableNumber).ToList();
            ViewData["Statuses"] = Enum.GetValues<ReservationStatus>();
            return View(model);
        }

        // Look up existing guest by phone number, or create a new guest record.
        var guest = await _context.Guests
            .FirstOrDefaultAsync(g => g.PhoneNumber == model.GuestPhoneNumber);
        var createdGuest = false;

        if (guest == null)
        {
            guest = new Guest
            {
                FirstName = model.GuestFirstName!.Trim(),
                LastName = model.GuestLastName!.Trim(),
                PhoneNumber = model.GuestPhoneNumber!.Trim(),
                Email = model.GuestEmail?.Trim() ?? string.Empty,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };
            _context.Guests.Add(guest);
            await _context.SaveChangesAsync();
            createdGuest = true;
        }

        // Combine date and start time into a single date-time.
        var startDateTime = model.ReservationDate.Date + model.StartTime;

        var result = await _reservationService.CreateAsync(
            guest.GuestId,
            model.TableId,
            startDateTime,
            model.PartySize,
            ReservationStatus.Pending);

        if (!result.Success)
        {
            if (createdGuest)
            {
                _context.Guests.Remove(guest);
                await _context.SaveChangesAsync();
            }

            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Operation failed.");
            ViewData["Tables"] = _context.DiningTables.Where(t => t.IsActive).OrderBy(t => t.TableNumber).ToList();
            ViewData["Statuses"] = Enum.GetValues<ReservationStatus>();
            return View(model);
        }

        TempData["SuccessMessage"] = $"Reservation created for {guest.FullName()}.";

        // Authorized users see the reservation details; guests return to availability.
        if (User.IsInRole("Receptionist") || User.IsInRole("Restaurant Staff") || User.IsInRole("Manager") )
        {
            return RedirectToAction(nameof(Details), new { id = result.Reservation!.ReservationId });
        }
        return RedirectToAction(nameof(Index));
    }

    // GET: Reservations/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var reservation = await _context.Reservations.FindAsync(id);
        if (reservation == null)
        {
            return NotFound();
        }

        // Terminal statuses cannot be edited.
        if (reservation.Status == ReservationStatus.Cancelled ||
            reservation.Status == ReservationStatus.NoShow)
        {
            TempData["ErrorMessage"] = $"Cannot edit a {reservation.Status} reservation.";
            return RedirectToAction(nameof(Details), new { id });
        }

        ViewData["Guests"] = _context.Guests.Where(g => g.IsActive).OrderBy(g => g.LastName).ToList();
        ViewData["Tables"] = _context.DiningTables.Where(t => t.IsActive).OrderBy(t => t.TableNumber).ToList();
        ViewData["Statuses"] = Enum.GetValues<ReservationStatus>();

        var model = new ReservationViewModel
        {
            ReservationId = reservation.ReservationId,
            GuestId = reservation.GuestId,
            TableId = reservation.TableId,
            ReservationDate = reservation.StartDateTime.Date,
            StartTime = reservation.StartDateTime.TimeOfDay,
            PartySize = reservation.PartySize,
            Status = reservation.Status
        };

        return View(model);
    }

    // POST: Reservations/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ReservationViewModel model)
    {
        if (id != model.ReservationId)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            ViewData["Guests"] = _context.Guests.Where(g => g.IsActive).OrderBy(g => g.LastName).ToList();
            ViewData["Tables"] = _context.DiningTables.Where(t => t.IsActive).OrderBy(t => t.TableNumber).ToList();
            ViewData["Statuses"] = Enum.GetValues<ReservationStatus>();
            return View(model);
        }

        var startDateTime = model.ReservationDate.Date + model.StartTime;

        var result = await _reservationService.UpdateAsync(
            model.ReservationId.Value,
            model.GuestId,
            model.TableId,
            startDateTime,
            model.PartySize);

        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Operation failed.");
            ViewData["Guests"] = _context.Guests.Where(g => g.IsActive).OrderBy(g => g.LastName).ToList();
            ViewData["Tables"] = _context.DiningTables.Where(t => t.IsActive).OrderBy(t => t.TableNumber).ToList();
            ViewData["Statuses"] = Enum.GetValues<ReservationStatus>();
            return View(model);
        }

        TempData["SuccessMessage"] = "Reservation updated successfully.";
        return RedirectToAction(nameof(Details), new { id = result.Reservation!.ReservationId });
    }

    // POST: Reservations/Cancel/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var (success, errorMessage) = await _reservationService.CancelAsync(id);
        if (!success)
        {
            TempData["ErrorMessage"] = errorMessage;
            return RedirectToAction(nameof(Details), new { id });
        }

        TempData["SuccessMessage"] = "Reservation cancelled.";
        return RedirectToAction(nameof(Index));
    }

    // POST: Reservations/CheckIn/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CheckIn(int id)
    {
        var (success, errorMessage) = await _reservationService.CheckInAsync(id);
        if (!success)
        {
            TempData["ErrorMessage"] = errorMessage;
            return RedirectToAction(nameof(Details), new { id });
        }

        TempData["SuccessMessage"] = "Guest checked in.";
        return RedirectToAction(nameof(Details), new { id });
    }

    // POST: Reservations/UpdateStatus/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = "CanUpdateReservationStatus")]
    public async Task<IActionResult> UpdateStatus(int id, ReservationStatus status)
    {
        var (success, errorMessage) = await _reservationService.UpdateStatusAsync(id, status);
        if (!success)
        {
            TempData["ErrorMessage"] = errorMessage;
            return RedirectToAction(nameof(Details), new { id });
        }

        TempData["SuccessMessage"] = $"Status updated to {status}.";
        return RedirectToAction(nameof(Details), new { id });
    }
}
