using KomfortOtdykh.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace KomfortOtdykh.Controllers.Api;

[ApiController]
[Route("api")]
[Tags("Заявки")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class BookingsApiController : ControllerBase
{
    private readonly BookingService _bookings;

    public BookingsApiController(BookingService bookings) => _bookings = bookings;

    [HttpGet("bookings")]
    public async Task<IReadOnlyList<BookingResponse>> List(
        [FromQuery] BookingStatus? status,
        [FromQuery] int? clientId,
        [FromQuery] int? tourId) =>
        await _bookings.ListAsync(status, clientId, tourId);

    [HttpGet("bookings/{id:int}")]
    public async Task<ActionResult<BookingResponse>> Get(int id)
    {
        var booking = await _bookings.GetAsync(id);
        return booking is null ? NotFound(new { message = "Заявка не найдена." }) : booking;
    }

    [HttpPost("bookings")]
    public async Task<ActionResult<BookingResponse>> Create(StaffBookingInput input)
    {
        var booking = await _bookings.CreateForClientAsync(input);
        return CreatedAtAction(nameof(Get), new { id = booking.Id }, booking);
    }

    [HttpPost("tours/{tourId:int}/booking-requests")]
    [AllowAnonymous]
    public async Task<ActionResult<BookingResponse>> RequestSeat(int tourId, BookingRequestInput input)
    {
        var booking = await _bookings.CreateRequestAsync(tourId, input);
        return CreatedAtAction(nameof(Get), new { id = booking.Id }, booking);
    }

    [HttpPut("bookings/{id:int}")]
    public async Task<BookingResponse> Update(int id, BookingUpdateInput input) =>
        await _bookings.UpdateAsync(id, input);

    [HttpDelete("bookings/{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _bookings.DeleteAsync(id);
        return NoContent();
    }
}
