namespace KomfortOtdykh.Controllers;

public class StatusController : Controller
{
    [HttpGet("/status/{code:int}")]
    public IActionResult Show(int code)
    {
        Response.StatusCode = code;
        ViewData["Code"] = code;
        ViewData["Title"] = code == 404 ? "Не найдено" : "Ошибка";
        return View("~/Views/Shared/Missing.cshtml");
    }
}
