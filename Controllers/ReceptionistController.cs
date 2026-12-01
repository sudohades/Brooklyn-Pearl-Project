using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BrooklynPearlManagement.Controllers;

/// <summary>
/// Receptionist landing page. Receptionists open here instead of the
/// guest-facing booking homepage and are presented with quick actions
/// for guests, dining tables, and reservations.
/// </summary>
[Authorize(Roles = "Receptionist")]
public class ReceptionistController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
