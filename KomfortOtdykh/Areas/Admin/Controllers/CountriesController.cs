using KomfortOtdykh.Services;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace KomfortOtdykh.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
[Route("admin/countries")]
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

    [HttpGet("new")]
    public IActionResult Create()
    {
        ViewData["Title"] = "Новая страна";
        ViewData["Heading"] = "Новая страна";
        return View("Form", new CountryInput());
    }

    [HttpPost("new")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CountryInput input)
    {
        ViewData["Title"] = "Новая страна";
        ViewData["Heading"] = "Новая страна";
        if (!ModelState.IsValid)
            return View("Form", input);

        try
        {
            await _catalog.CreateCountryAsync(input);
            TempData["Ok"] = "Страна добавлена.";
            return RedirectToAction(nameof(Index));
        }
        catch (AppException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View("Form", input);
        }
    }

    [HttpGet("{id:int}/edit")]
    public async Task<IActionResult> Edit(int id)
    {
        var country = await _catalog.GetCountryAsync(id);
        if (country is null)
            return Missing();

        ViewData["Title"] = country.Name;
        ViewData["Heading"] = country.Name;
        return View("Form", new CountryInput
        {
            Name = country.Name,
            Code = country.Code,
            Description = country.Description
        });
    }

    [HttpPost("{id:int}/edit")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CountryInput input)
    {
        ViewData["Title"] = "Страна";
        ViewData["Heading"] = string.IsNullOrWhiteSpace(input.Name) ? "Страна" : input.Name;
        if (!ModelState.IsValid)
            return View("Form", input);

        try
        {
            await _catalog.UpdateCountryAsync(id, input);
            TempData["Ok"] = "Страна сохранена.";
            return RedirectToAction(nameof(Index));
        }
        catch (AppException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View("Form", input);
        }
    }

    [HttpPost("{id:int}/delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _catalog.DeleteCountryAsync(id);
            TempData["Ok"] = "Страна удалена.";
        }
        catch (AppException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    private IActionResult Missing()
    {
        Response.StatusCode = 404;
        ViewData["Title"] = "Не найдено";
        return View("~/Views/Shared/Missing.cshtml");
    }
}
