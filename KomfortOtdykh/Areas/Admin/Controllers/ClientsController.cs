using KomfortOtdykh.Services;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace KomfortOtdykh.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
[Route("admin/clients")]
public class ClientsController : Controller
{
    private readonly ClientService _clients;

    public ClientsController(ClientService clients) => _clients = clients;

    [HttpGet("")]
    public async Task<IActionResult> Index(string? search)
    {
        ViewData["Title"] = "Клиенты";
        return View(new ClientListViewModel
        {
            Search = search,
            Clients = await _clients.ListAsync(search)
        });
    }

    [HttpGet("new")]
    public IActionResult Create()
    {
        ViewData["Title"] = "Новый клиент";
        ViewData["Heading"] = "Новый клиент";
        return View("Form", new ClientInput());
    }

    [HttpPost("new")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ClientInput input)
    {
        ViewData["Title"] = "Новый клиент";
        ViewData["Heading"] = "Новый клиент";
        if (!ModelState.IsValid)
            return View("Form", input);

        try
        {
            await _clients.CreateAsync(input);
            TempData["Ok"] = "Клиент добавлен.";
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
        var client = await _clients.GetAsync(id);
        if (client is null)
            return Missing();

        ViewData["Title"] = client.FullName;
        ViewData["Heading"] = client.FullName;
        return View("Form", new ClientInput
        {
            FullName = client.FullName,
            Email = client.Email,
            Phone = client.Phone,
            PassportNumber = client.PassportNumber,
            BirthDate = client.BirthDate
        });
    }

    [HttpPost("{id:int}/edit")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ClientInput input)
    {
        ViewData["Title"] = "Клиент";
        ViewData["Heading"] = string.IsNullOrWhiteSpace(input.FullName) ? "Клиент" : input.FullName;
        if (!ModelState.IsValid)
            return View("Form", input);

        try
        {
            await _clients.UpdateAsync(id, input);
            TempData["Ok"] = "Клиент сохранён.";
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
            await _clients.DeleteAsync(id);
            TempData["Ok"] = "Клиент удалён.";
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
