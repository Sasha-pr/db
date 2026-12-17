using KomfortOtdykh.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace KomfortOtdykh.Controllers.Api;

[ApiController]
[Route("api/tours")]
[Tags("Туры")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class ToursApiController : ControllerBase
{
    private readonly CatalogService _catalog;

    public ToursApiController(CatalogService catalog) => _catalog = catalog;

    [HttpGet]
    [AllowAnonymous]
    public async Task<IReadOnlyList<TourResponse>> List(
        [FromQuery] string? country,
        [FromQuery] int? countryId,
        [FromQuery] bool? published,
        [FromQuery] bool upcoming = false) =>
        await _catalog.ListToursAsync(country, countryId, published, upcoming);

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<ActionResult<TourResponse>> Get(int id)
    {
        var tour = await _catalog.GetTourAsync(id);
        return tour is null ? NotFound(new { message = "Тур не найден." }) : tour;
    }

    [HttpPost]
    public async Task<ActionResult<TourResponse>> Create(TourInput input)
    {
        var tour = await _catalog.CreateTourAsync(input);
        return CreatedAtAction(nameof(Get), new { id = tour.Id }, tour);
    }

    [HttpPut("{id:int}")]
    public async Task<TourResponse> Update(int id, TourInput input) =>
        await _catalog.UpdateTourAsync(id, input);

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _catalog.DeleteTourAsync(id);
        return NoContent();
    }
}
