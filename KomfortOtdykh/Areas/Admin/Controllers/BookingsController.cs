using KomfortOtdykh.Services;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace KomfortOtdykh.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
[Route("admin/bookings")]
public class BookingsController : Controller
{
    private readonly BookingService _bookings;
    private readonly ClientService _clients;
    private readonly CatalogService _catalog;
    private readonly PaymentService _payments;

    public BookingsController(
        BookingService bookings,
        ClientService clients,
        CatalogService catalog,
        PaymentService payments)
    {
        _bookings = bookings;
        _clients = clients;
        _catalog = catalog;
        _payments = payments;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(BookingStatus? status)
    {
        ViewData["Title"] = "Заявки";
        return View(new BookingListViewModel
        {
            Status = status,
            Bookings = await _bookings.ListAsync(status, null, null)
        });
    }

    [HttpGet("new")]
    public async Task<IActionResult> Create()
    {
        ViewData["Title"] = "Новая заявка";
        return View("Form", await Form(new StaffBookingInput()));
    }

    [HttpPost("new")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(StaffBookingFormViewModel model)
    {
        ViewData["Title"] = "Новая заявка";
        if (!ModelState.IsValid)
        {
            await Fill(model);
            return View("Form", model);
        }

        try
        {
            var booking = await _bookings.CreateForClientAsync(model.Input);
            TempData["Ok"] = "Заявка создана.";
            return RedirectToAction(nameof(Edit), new { id = booking.Id });
        }
        catch (AppException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await Fill(model);
            return View("Form", model);
        }
    }

    [HttpGet("{id:int}/edit")]
    public async Task<IActionResult> Edit(int id)
    {
        var booking = await _bookings.GetAsync(id);
        if (booking is null)
            return Missing();

        ViewData["Title"] = $"Заявка {booking.Id}";
        return View(new BookingEditViewModel
        {
            Booking = booking,
            Input = new BookingUpdateInput
            {
                Persons = booking.Persons,
                Status = booking.Status,
                Comment = booking.Comment
            },
            Payments = await _payments.ListAsync(id),
            Payment = new PaymentInput { BookingId = id, Status = PaymentStatus.Paid, Method = PaymentMethod.Card }
        });
    }

    [HttpPost("{id:int}/edit")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, BookingUpdateInput input)
    {
        if (!ModelState.IsValid)
        {
            var current = await _bookings.GetAsync(id);
            if (current is null)
                return Missing();

            ViewData["Title"] = $"Заявка {id}";
            return View(new BookingEditViewModel
            {
                Booking = current,
                Input = input,
                Payments = await _payments.ListAsync(id),
                Payment = new PaymentInput { BookingId = id, Status = PaymentStatus.Paid }
            });
        }

        try
        {
            await _bookings.UpdateAsync(id, input);
            TempData["Ok"] = "Заявка сохранена.";
        }
        catch (AppException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Edit), new { id });
    }

    [HttpPost("{id:int}/delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _bookings.DeleteAsync(id);
            TempData["Ok"] = "Заявка удалена.";
            return RedirectToAction(nameof(Index));
        }
        catch (AppException ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction(nameof(Edit), new { id });
        }
    }

    private async Task<StaffBookingFormViewModel> Form(StaffBookingInput input)
    {
        var model = new StaffBookingFormViewModel { Input = input };
        await Fill(model);
        return model;
    }

    private async Task Fill(StaffBookingFormViewModel model)
    {
        model.Clients = await _clients.ListAsync(null);
        model.Tours = await _catalog.ListToursAsync(null, null, null, upcomingOnly: false);
    }

    private IActionResult Missing()
    {
        Response.StatusCode = 404;
        ViewData["Title"] = "Не найдено";
        return View("~/Views/Shared/Missing.cshtml");
    }
}
