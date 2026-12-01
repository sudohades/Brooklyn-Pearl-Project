using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BrooklynPearlManagement.Controllers;

/// <summary>
/// Restaurant Staff landing page. Restaurant staff open here instead of the
/// guest-facing booking homepage and are presented with quick actions for
/// dining tables and reservations.
/// </summary>
[Authorize(Roles = "Restaurant Staff")]
public class RestaurantStaffController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
