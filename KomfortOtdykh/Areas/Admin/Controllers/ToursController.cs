using KomfortOtdykh.Services;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace KomfortOtdykh.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
[Route("admin/tours")]
public class ToursController : Controller
{
    private readonly CatalogService _catalog;

    public ToursController(CatalogService catalog) => _catalog = catalog;

    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "Туры";
        return View(await _catalog.ListToursAsync(null, null, null, upcomingOnly: false));
    }

    [HttpGet("new")]
    public async Task<IActionResult> Create()
    {
        ViewData["Title"] = "Новый тур";
        ViewData["Heading"] = "Новый тур";
        return View("Form", await Form(new TourInput { IsPublished = true, SeatsTotal = 16 }));
    }

    [HttpPost("new")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TourFormViewModel model)
    {
        ViewData["Title"] = "Новый тур";
        ViewData["Heading"] = "Новый тур";
        if (!ModelState.IsValid)
        {
            model.Countries = await _catalog.ListCountriesAsync();
            return View("Form", model);
        }

        try
        {
            await _catalog.CreateTourAsync(model.Input);
            TempData["Ok"] = "Тур добавлен.";
            return RedirectToAction(nameof(Index));
        }
        catch (AppException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            model.Countries = await _catalog.ListCountriesAsync();
            return View("Form", model);
        }
    }

    [HttpGet("{id:int}/edit")]
    public async Task<IActionResult> Edit(int id)
    {
        var tour = await _catalog.GetTourAsync(id);
        if (tour is null)
            return Missing();

        ViewData["Title"] = tour.Title;
        ViewData["Heading"] = tour.Title;
        return View("Form", await Form(new TourInput
        {
            CountryId = tour.CountryId,
            Title = tour.Title,
            City = tour.City,
            Hotel = tour.Hotel,
            Description = tour.Description,
            MealPlan = tour.MealPlan,
            StartDate = tour.StartDate,
            EndDate = tour.EndDate,
            Price = tour.Price,
            SeatsTotal = tour.SeatsTotal,
            IsPublished = tour.IsPublished
        }));
    }

    [HttpPost("{id:int}/edit")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, TourFormViewModel model)
    {
        ViewData["Title"] = "Тур";
        ViewData["Heading"] = string.IsNullOrWhiteSpace(model.Input.Title) ? "Тур" : model.Input.Title;
        if (!ModelState.IsValid)
        {
            model.Countries = await _catalog.ListCountriesAsync();
            return View("Form", model);
        }

        try
        {
            await _catalog.UpdateTourAsync(id, model.Input);
            TempData["Ok"] = "Тур сохранён.";
            return RedirectToAction(nameof(Index));
        }
        catch (AppException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            model.Countries = await _catalog.ListCountriesAsync();
            return View("Form", model);
        }
    }

    [HttpPost("{id:int}/delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _catalog.DeleteTourAsync(id);
            TempData["Ok"] = "Тур удалён.";
        }
        catch (AppException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task<TourFormViewModel> Form(TourInput input) => new()
    {
        Input = input,
        Countries = await _catalog.ListCountriesAsync()
    };

    private IActionResult Missing()
    {
        Response.StatusCode = 404;
        ViewData["Title"] = "Не найдено";
        return View("~/Views/Shared/Missing.cshtml");
    }
}
