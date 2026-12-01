using System.Linq;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BrooklynPearlManagement.Data;
using BrooklynPearlManagement.Models;
using BrooklynPearlManagement.ViewModels;

namespace BrooklynPearlManagement.Controllers;

[Authorize(Policy = "CanManageTables")]
public class TablesController : Controller
{
    private readonly ApplicationDbContext _context;

    public TablesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Tables — listing with optional search and active/inactive filter
    public async Task<IActionResult> Index(string? searchTerm, bool? showInactiveOnly)
    {
        var tables = _context.DiningTables.AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim();
            tables = tables.Where(t =>
                t.TableNumber.Contains(term) ||
                (t.Description != null && t.Description.Contains(term)));
        }

        if (showInactiveOnly == true)
        {
            tables = tables.Where(t => !t.IsActive);
        }
        else
        {
            tables = tables.Where(t => t.IsActive);
        }

        var model = new TableViewModel
        {
            SearchTerm = searchTerm,
            ShowInactiveOnly = showInactiveOnly
        };

        ViewData["Tables"] = await tables
            .OrderBy(t => t.TableNumber)
            .ToListAsync();

        return View(model);
    }

    // GET: Tables/Details/5 — table details
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var table = await _context.DiningTables
            .Include(t => t.Reservations)
            .ThenInclude(r => r.Guest)
            .FirstOrDefaultAsync(t => t.TableId == id);

        if (table == null)
        {
            return NotFound();
        }

        return View(table);
    }

    // GET: Tables/Create
    public IActionResult Create()
    {
        return View(new TableViewModel());
    }

    // POST: Tables/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TableViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // Prevent duplicate table numbers (case-insensitive)
        var tableNumberExists = await _context.DiningTables
            .AnyAsync(t => t.TableNumber.ToLower() == model.TableNumber.Trim().ToLower());
        if (tableNumberExists)
        {
            ModelState.AddModelError(nameof(model.TableNumber),
                "A table with this number already exists.");
            return View(model);
        }

        var table = new DiningTable
        {
            TableNumber = model.TableNumber.Trim(),
            Capacity = model.Capacity,
            Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim(),
            IsActive = true
        };

        _context.Add(table);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Table {table.TableNumber} registered successfully.";
        return RedirectToAction(nameof(Index));
    }

    // GET: Tables/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var table = await _context.DiningTables.FindAsync(id);
        if (table == null)
        {
            return NotFound();
        }

        var model = new TableViewModel
        {
            TableId = table.TableId,
            TableNumber = table.TableNumber,
            Capacity = table.Capacity,
            Description = table.Description,
            IsActive = table.IsActive
        };

        return View(model);
    }

    // POST: Tables/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, TableViewModel model)
    {
        if (id != model.TableId)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var table = await _context.DiningTables.FindAsync(id);
        if (table == null)
        {
            return NotFound();
        }

        // Prevent duplicate table numbers among other tables
        var tableNumberExists = await _context.DiningTables
            .AnyAsync(t => t.TableId != id &&
                t.TableNumber.ToLower() == model.TableNumber.Trim().ToLower());
        if (tableNumberExists)
        {
            ModelState.AddModelError(nameof(model.TableNumber),
                "A table with this number already exists.");
            return View(model);
        }

        table.TableNumber = model.TableNumber.Trim();
        table.Capacity = model.Capacity;
        table.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();
        table.IsActive = model.IsActive;

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Table {table.TableNumber} updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    // POST: Tables/Deactivate/5 — deactivate instead of delete (preserves reservation history)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Deactivate(int id)
    {
        var table = await _context.DiningTables.FindAsync(id);
        if (table == null)
        {
            return NotFound();
        }

        table.IsActive = false;
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Table {table.TableNumber} has been deactivated. Its reservation history is preserved.";
        return RedirectToAction(nameof(Index), new { showInactiveOnly = false });
    }

    // POST: Tables/Reactivate/5 — reactivate a deactivated table
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reactivate(int id)
    {
        var table = await _context.DiningTables.FindAsync(id);
        if (table == null)
        {
            return NotFound();
        }

        table.IsActive = true;
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Table {table.TableNumber} has been reactivated.";
        return RedirectToAction(nameof(Index), new { showInactiveOnly = true });
    }
}
