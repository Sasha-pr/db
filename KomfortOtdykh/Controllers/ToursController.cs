using KomfortOtdykh.Services;

namespace KomfortOtdykh.Controllers;

[Route("tours")]
public class ToursController : Controller
{
    private readonly CatalogService _catalog;
    private readonly BookingService _bookings;

    public ToursController(CatalogService catalog, BookingService bookings)
    {
        _catalog = catalog;
        _bookings = bookings;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(string? country)
    {
        var countries = await _catalog.ListCountriesAsync();
        var selected = countries.FirstOrDefault(c =>
            string.Equals(c.Code, country, StringComparison.OrdinalIgnoreCase));
        ViewData["Title"] = selected is null ? "Туры" : selected.Name;
        return View(new TourListViewModel
        {
            CountryCode = selected?.Code ?? country,
            CountryName = selected?.Name,
            Countries = countries,
            Tours = await _catalog.ListToursAsync(selected?.Code ?? country, null, published: true, upcomingOnly: true)
        });
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Details(int id)
    {
        var tour = await _catalog.GetTourAsync(id);
        if (tour is null || !tour.IsPublished)
            return Missing();

        ViewData["Title"] = tour.Title;
        return View(new TourPageViewModel { Tour = tour });
    }

    [HttpPost("{id:int}/book")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Book(int id, BookingRequestInput form)
    {
        var tour = await _catalog.GetTourAsync(id);
        if (tour is null || !tour.IsPublished)
            return Missing();

        ViewData["Title"] = tour.Title;
        var page = new TourPageViewModel { Tour = tour, Form = form };
        if (!ModelState.IsValid)
            return View("Details", page);

        try
        {
            var booking = await _bookings.CreateRequestAsync(id, form);
            ViewData["Title"] = "Заявка принята";
            return View("Booked", booking);
        }
        catch (AppException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View("Details", page);
        }
    }

    private IActionResult Missing()
    {
        Response.StatusCode = 404;
        ViewData["Title"] = "Не найдено";
        return View("Missing");
    }
}
