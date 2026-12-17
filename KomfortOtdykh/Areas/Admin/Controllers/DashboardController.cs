using KomfortOtdykh.Services;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace KomfortOtdykh.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
[Route("admin")]
public class DashboardController : Controller
{
    private readonly DashboardService _dashboard;

    public DashboardController(DashboardService dashboard) => _dashboard = dashboard;

    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "Обзор";
        return View(await _dashboard.GetAsync());
    }
}
