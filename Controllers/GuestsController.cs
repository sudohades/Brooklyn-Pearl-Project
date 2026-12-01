using System.Linq;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BrooklynPearlManagement.Data;
using BrooklynPearlManagement.Models;
using BrooklynPearlManagement.ViewModels;

namespace BrooklynPearlManagement.Controllers;

[Authorize(Policy = "CanManageGuests")]
public class GuestsController : Controller
{
    private readonly ApplicationDbContext _context;

    public GuestsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Guests — listing with optional search
    public async Task<IActionResult> Index(string? searchTerm)
    {
        var guests = _context.Guests.AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim();
            guests = guests.Where(g =>
                g.FirstName.Contains(term) ||
                g.LastName.Contains(term) ||
                g.PhoneNumber.Contains(term) ||
                g.Email.Contains(term));
        }

        var model = new GuestViewModel
        {
            SearchTerm = searchTerm
        };

        ViewData["Guests"] = await guests
            .OrderBy(g => g.LastName)
            .ThenBy(g => g.FirstName)
            .ToListAsync();

        return View(model);
    }

    // GET: Guests/Details/5 — guest details and reservation history
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var guest = await _context.Guests
            .Include(g => g.Reservations)
            .ThenInclude(r => r.Table)
            .FirstOrDefaultAsync(g => g.GuestId == id);

        if (guest == null)
        {
            return NotFound();
        }

        return View(guest);
    }

    // GET: Guests/Create
    public IActionResult Create()
    {
        return View(new GuestViewModel());
    }

    // POST: Guests/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(GuestViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // Prevent duplicate email among active guests
        var normalizedEmail = model.Email.Trim().ToLower();
        var emailExists = await _context.Guests
            .AnyAsync(g => g.Email.ToLower() == normalizedEmail);
        if (emailExists)
        {
            ModelState.AddModelError(nameof(model.Email), "A guest with this email address already exists.");
            return View(model);
        }

        var guest = new Guest
        {
            FirstName = model.FirstName.Trim(),
            LastName = model.LastName.Trim(),
            PhoneNumber = model.PhoneNumber.Trim(),
            Email = model.Email.Trim(),
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        _context.Add(guest);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Guest {guest.FullName()} registered successfully.";
        return RedirectToAction(nameof(Index));
    }

    // GET: Guests/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var guest = await _context.Guests.FindAsync(id);
        if (guest == null)
        {
            return NotFound();
        }

        var model = new GuestViewModel
        {
            GuestId = guest.GuestId,
            FirstName = guest.FirstName,
            LastName = guest.LastName,
            PhoneNumber = guest.PhoneNumber,
            Email = guest.Email,
            IsActive = guest.IsActive
        };

        return View(model);
    }

    // POST: Guests/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, GuestViewModel model)
    {
        if (id != model.GuestId)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var guest = await _context.Guests.FindAsync(id);
        if (guest == null)
        {
            return NotFound();
        }

        // Prevent duplicate email among other active guests
        var normalizedEmail = model.Email.Trim().ToLower();
        var emailExists = await _context.Guests
            .AnyAsync(g => g.GuestId != id && g.Email.ToLower() == normalizedEmail);
        if (emailExists)
        {
            ModelState.AddModelError(nameof(model.Email), "A guest with this email address already exists.");
            return View(model);
        }

        guest.FirstName = model.FirstName.Trim();
        guest.LastName = model.LastName.Trim();
        guest.PhoneNumber = model.PhoneNumber.Trim();
        guest.Email = model.Email.Trim();
        guest.IsActive = model.IsActive;

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Guest {guest.FullName()} updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    // POST: Guests/Deactivate/5 — deactivate instead of delete (preserves history)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Deactivate(int id)
    {
        var guest = await _context.Guests.FindAsync(id);
        if (guest == null)
        {
            return NotFound();
        }

        guest.IsActive = false;
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Guest {guest.FullName()} has been deactivated. Their reservation history is preserved.";
        return RedirectToAction(nameof(Index));
    }
}
