using System.ComponentModel.DataAnnotations;
using System.Globalization;
using MeetingRoomBooking.Application.DTOs;
using MeetingRoomBooking.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace MeetingRoomBooking.API.Controllers;

[ApiController]
[Route("api/rooms")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
public sealed class RoomsController(RoomService rooms, BookingService bookings) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<RoomResponse>>(StatusCodes.Status200OK)]
    public async Task<IReadOnlyList<RoomResponse>> GetAll(CancellationToken cancellationToken) =>
        await rooms.GetAllAsync(cancellationToken);

    [HttpGet("{roomId}/bookings")]
    [ProducesResponseType<IReadOnlyList<BookingResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IReadOnlyList<BookingResponse>> GetBookings(
        int roomId, [FromQuery] string date, CancellationToken cancellationToken)
    {
        if (!DateOnly.TryParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out var utcDate))
            throw new ValidationException("Use YYYY-MM-DD for the UTC date.");

        return await bookings.GetActiveForDateAsync(new(roomId, utcDate), cancellationToken);
    }
}
