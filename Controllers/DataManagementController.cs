using System.IO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Hosting;
using BrooklynPearlManagement.Services;

namespace BrooklynPearlManagement.Controllers;

/// <summary>
/// Data Management provides database backup operations and feedback.
/// </summary>
[Authorize(Policy = "CanBackupDatabase")]
public class DataManagementController : Controller
{
    private readonly BackupService _backupService;
    private readonly IWebHostEnvironment _environment;

    public DataManagementController(BackupService backupService, IWebHostEnvironment environment)
    {
        _backupService = backupService;
        _environment = environment;
    }

    // GET: DataManagement
    public IActionResult Index()
    {
        var backups = _backupService.ListBackups();
        ViewData["Backups"] = backups;
        return View();
    }

    // POST: DataManagement/Backup
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Backup()
    {
        var result = await _backupService.CreateBackupAsync();

        if (result.Success)
        {
            TempData["SuccessMessage"] = result.Message;
        }
        else
        {
            TempData["ErrorMessage"] = result.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    // GET: DataManagement/DownloadBackup?fileName=...
    public IActionResult DownloadBackup(string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
        {
            return NotFound();
        }

        var backupDirectory = Path.Combine(_environment.ContentRootPath, "Data", "Backups");
        var filePath = Path.Combine(backupDirectory, fileName);

        var fullBackupDir = Path.GetFullPath(backupDirectory);
        var fullFilePath = Path.GetFullPath(filePath);
        if (!fullFilePath.StartsWith(fullBackupDir + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
        {
            return NotFound();
        }

        if (!System.IO.File.Exists(fullFilePath))
        {
            return NotFound();
        }

        return PhysicalFile(fullFilePath, "application/octet-stream", fileName);
    }
}
