using KomfortOtdykh.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace KomfortOtdykh.Controllers.Api;

[ApiController]
[Route("api/clients")]
[Tags("Клиенты")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class ClientsApiController : ControllerBase
{
    private readonly ClientService _clients;

    public ClientsApiController(ClientService clients) => _clients = clients;

    [HttpGet]
    public async Task<IReadOnlyList<ClientResponse>> List([FromQuery] string? search) =>
        await _clients.ListAsync(search);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ClientResponse>> Get(int id)
    {
        var client = await _clients.GetAsync(id);
        return client is null ? NotFound(new { message = "Клиент не найден." }) : client;
    }

    [HttpPost]
    public async Task<ActionResult<ClientResponse>> Create(ClientInput input)
    {
        var client = await _clients.CreateAsync(input);
        return CreatedAtAction(nameof(Get), new { id = client.Id }, client);
    }

    [HttpPut("{id:int}")]
    public async Task<ClientResponse> Update(int id, ClientInput input) =>
        await _clients.UpdateAsync(id, input);

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _clients.DeleteAsync(id);
        return NoContent();
    }
}
