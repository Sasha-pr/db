using KomfortOtdykh.Services;

namespace KomfortOtdykh.Controllers;

public class HomeController : Controller
{
    private readonly CatalogService _catalog;

    public HomeController(CatalogService catalog) => _catalog = catalog;

    [HttpGet("/")]
    public async Task<IActionResult> Index()
    {
        var countries = await _catalog.ListCountriesAsync();
        var upcoming = await _catalog.ListToursAsync(null, null, published: true, upcomingOnly: true);
        ViewData["Title"] = "Главная";
        return View(new HomeViewModel
        {
            Countries = countries,
            Upcoming = upcoming.Take(3).ToList(),
            Next = upcoming.FirstOrDefault()
        });
    }

    [HttpGet("/about")]
    public IActionResult About()
    {
        ViewData["Title"] = "О компании";
        return View();
    }
}
