using KomfortOtdykh.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace KomfortOtdykh.Controllers.Api;

[ApiController]
[Route("api/countries")]
[Tags("Страны")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class CountriesApiController : ControllerBase
{
    private readonly CatalogService _catalog;

    public CountriesApiController(CatalogService catalog) => _catalog = catalog;

    [HttpGet]
    [AllowAnonymous]
    public async Task<IReadOnlyList<CountryResponse>> List() => await _catalog.ListCountriesAsync();

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<ActionResult<CountryResponse>> Get(int id)
    {
        var country = await _catalog.GetCountryAsync(id);
        return country is null ? NotFound(new { message = "Страна не найдена." }) : country;
    }

    [HttpPost]
    public async Task<ActionResult<CountryResponse>> Create(CountryInput input)
    {
        var country = await _catalog.CreateCountryAsync(input);
        return CreatedAtAction(nameof(Get), new { id = country.Id }, country);
    }

    [HttpPut("{id:int}")]
    public async Task<CountryResponse> Update(int id, CountryInput input) =>
        await _catalog.UpdateCountryAsync(id, input);

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _catalog.DeleteCountryAsync(id);
        return NoContent();
    }
}
