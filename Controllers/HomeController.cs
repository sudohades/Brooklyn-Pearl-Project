using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using BrooklynPearlManagement.Models;

namespace BrooklynPearlManagement.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        // Authorized staff open on their own role-specific dashboard, never on
        // the guest-facing booking homepage. Only unauthenticated users (guests)
        // see the public booking page.
        if (User.IsInRole("Manager"))
        {
            return RedirectToAction("Index", "Dashboard");
        }

        if (User.IsInRole("Receptionist"))
        {
            return RedirectToAction("Index", "Receptionist");
        }

        if (User.IsInRole("Restaurant Staff"))
        {
            return RedirectToAction("Index", "RestaurantStaff");
        }

        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
