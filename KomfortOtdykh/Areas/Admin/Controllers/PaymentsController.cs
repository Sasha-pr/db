using KomfortOtdykh.Services;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace KomfortOtdykh.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
[Route("admin/payments")]
public class PaymentsController : Controller
{
    private readonly PaymentService _payments;
    private readonly BookingService _bookings;

    public PaymentsController(PaymentService payments, BookingService bookings)
    {
        _payments = payments;
        _bookings = bookings;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "Оплаты";
        return View(await _payments.ListAsync(null));
    }

    [HttpGet("new")]
    public async Task<IActionResult> Create(int? bookingId)
    {
        ViewData["Title"] = "Новая оплата";
        ViewData["Heading"] = "Новая оплата";
        return View("Form", await Form(new PaymentInput
        {
            BookingId = bookingId ?? 0,
            Status = PaymentStatus.Paid,
            Method = PaymentMethod.Card
        }, id: 0));
    }

    [HttpPost("new")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PaymentFormViewModel model, string? back)
    {
        ViewData["Title"] = "Новая оплата";
        ViewData["Heading"] = "Новая оплата";
        if (!ModelState.IsValid)
        {
            await Fill(model);
            return View("Form", model);
        }

        try
        {
            var payment = await _payments.CreateAsync(model.Input);
            TempData["Ok"] = payment.Status == PaymentStatus.Paid && payment.Amount > 0
                ? "Оплата проведена."
                : "Запись об оплате сохранена.";
            return Back(back, model.Input.BookingId);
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
        var payment = await _payments.GetAsync(id);
        if (payment is null)
            return Missing();

        ViewData["Title"] = "Оплата";
        ViewData["Heading"] = "Оплата";
        return View("Form", await Form(new PaymentInput
        {
            BookingId = payment.BookingId,
            Amount = payment.Amount,
            Method = payment.Method,
            Status = payment.Status,
            PaidAt = payment.PaidAt,
            Note = payment.Note
        }, id));
    }

    [HttpPost("{id:int}/edit")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, PaymentFormViewModel model, string? back)
    {
        ViewData["Title"] = "Оплата";
        ViewData["Heading"] = "Оплата";
        if (!ModelState.IsValid)
        {
            model.Id = id;
            model.LockBooking = true;
            await Fill(model);
            return View("Form", model);
        }

        try
        {
            var payment = await _payments.UpdateAsync(id, model.Input);
            TempData["Ok"] = "Оплата сохранена.";
            return Back(back, payment.BookingId);
        }
        catch (AppException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            model.Id = id;
            model.LockBooking = true;
            await Fill(model);
            return View("Form", model);
        }
    }

    [HttpPost("{id:int}/pay")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkPaid(int id, string? back)
    {
        var payment = await _payments.GetAsync(id);
        if (payment is null)
            return Missing();

        try
        {
            await _payments.UpdateAsync(id, new PaymentInput
            {
                BookingId = payment.BookingId,
                Amount = payment.Amount,
                Method = payment.Method,
                Status = PaymentStatus.Paid,
                PaidAt = DateTimeOffset.Now,
                Note = payment.Note
            });
            TempData["Ok"] = "Оплата отмечена как прошедшая.";
        }
        catch (AppException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return Back(back, payment.BookingId);
    }

    [HttpPost("{id:int}/delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, string? back)
    {
        var payment = await _payments.GetAsync(id);
        try
        {
            await _payments.DeleteAsync(id);
            TempData["Ok"] = "Оплата удалена.";
        }
        catch (AppException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return Back(back, payment?.BookingId ?? 0);
    }

    private async Task<PaymentFormViewModel> Form(PaymentInput input, int id)
    {
        var model = new PaymentFormViewModel { Id = id, Input = input, LockBooking = id != 0 };
        await Fill(model);
        return model;
    }

    private async Task Fill(PaymentFormViewModel model)
    {
        model.Bookings = await _bookings.ListAsync(null, null, null);
        var selected = model.Bookings.FirstOrDefault(b => b.Id == model.Input.BookingId);
        model.BookingLabel = selected is null
            ? ""
            : $"№{selected.Id} · {selected.ClientName} · {selected.TourTitle}";
    }

    private IActionResult Back(string? back, int bookingId)
    {
        if (back == "booking" && bookingId > 0)
            return RedirectToAction("Edit", "Bookings", new { id = bookingId });
        return RedirectToAction(nameof(Index));
    }

    private IActionResult Missing()
    {
        Response.StatusCode = 404;
        ViewData["Title"] = "Не найдено";
        return View("~/Views/Shared/Missing.cshtml");
    }
}
