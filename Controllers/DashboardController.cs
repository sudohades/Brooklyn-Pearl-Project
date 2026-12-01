using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BrooklynPearlManagement.Controllers;

/// <summary>
/// Manager-only landing page. Managers are redirected here from the
/// guest-facing home page so they open on a management dashboard instead
/// of a page intended for guests.
/// </summary>
[Authorize(Roles = "Manager")]
public class DashboardController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
