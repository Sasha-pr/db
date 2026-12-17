using KomfortOtdykh.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace KomfortOtdykh.Controllers.Api;

[ApiController]
[Route("api/payments")]
[Tags("Оплаты")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class PaymentsApiController : ControllerBase
{
    private readonly PaymentService _payments;

    public PaymentsApiController(PaymentService payments) => _payments = payments;

    [HttpGet]
    public async Task<IReadOnlyList<PaymentResponse>> List([FromQuery] int? bookingId) =>
        await _payments.ListAsync(bookingId);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PaymentResponse>> Get(int id)
    {
        var payment = await _payments.GetAsync(id);
        return payment is null ? NotFound(new { message = "Оплата не найдена." }) : payment;
    }

    [HttpPost]
    public async Task<ActionResult<PaymentResponse>> Create(PaymentInput input)
    {
        var payment = await _payments.CreateAsync(input);
        return CreatedAtAction(nameof(Get), new { id = payment.Id }, payment);
    }

    [HttpPut("{id:int}")]
    public async Task<PaymentResponse> Update(int id, PaymentInput input) =>
        await _payments.UpdateAsync(id, input);

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _payments.DeleteAsync(id);
        return NoContent();
    }
}
