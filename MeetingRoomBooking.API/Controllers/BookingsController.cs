using MeetingRoomBooking.Application.DTOs;
using MeetingRoomBooking.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace MeetingRoomBooking.API.Controllers;

[ApiController]
[Route("api/bookings")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
public sealed class BookingsController(BookingService bookings) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<BookingResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<BookingResponse>> Create(
        CreateBookingRequest request, CancellationToken cancellationToken)
    {
        var booking = await bookings.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Cancel), new { id = booking.Id }, booking);
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Cancel(int id, CancellationToken cancellationToken)
    {
        await bookings.CancelAsync(id, cancellationToken);
        return NoContent();
    }
}
