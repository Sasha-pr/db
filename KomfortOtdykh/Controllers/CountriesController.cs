using KomfortOtdykh.Services;

namespace KomfortOtdykh.Controllers;

[Route("countries")]
public class CountriesController : Controller
{
    private readonly CatalogService _catalog;

    public CountriesController(CatalogService catalog) => _catalog = catalog;

    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "Страны";
        return View(await _catalog.ListCountriesAsync());
    }
}
