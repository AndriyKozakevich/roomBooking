using System.ComponentModel.DataAnnotations;
using MeetingRoomBooking.Application.DTOs;
using MeetingRoomBooking.Application.Exceptions;
using MeetingRoomBooking.Application.Interfaces;
using MeetingRoomBooking.Domain.Entities;
using MeetingRoomBooking.Domain.Enums;

namespace MeetingRoomBooking.Application.Services;

public sealed class BookingService(IRoomRepository rooms, IBookingRepository bookings)
{
    public async Task<IReadOnlyList<BookingResponse>> GetActiveForDateAsync(
        GetBookingsRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (request.Date == default)
            throw new ValidationException("A booking date is required.");

        await EnsureRoomExistsAsync(request.RoomId, cancellationToken);
        var schedule = await bookings.GetActiveForDateAsync(request.RoomId, request.Date, cancellationToken);
        return schedule.Select(ToResponse).ToArray();
    }

    public async Task<BookingResponse> CreateAsync(
        CreateBookingRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (string.IsNullOrWhiteSpace(request.Title))
            throw new ValidationException("A meeting title is required.");

        var title = request.Title.Trim();
        if (title.Length > 200 || title.Contains('\0'))
            throw new ValidationException("The title must contain at most 200 characters and no null characters.");

        var start = request.StartTimeUtc;
        var end = request.EndTimeUtc;
        if (start.Kind != DateTimeKind.Utc || end.Kind != DateTimeKind.Utc)
            throw new ValidationException("Start and end times must be UTC.");
        // PostgreSQL stores timestamps with microsecond precision.
        start = start.AddTicks(-(start.Ticks % TimeSpan.TicksPerMicrosecond));
        end = end.AddTicks(-(end.Ticks % TimeSpan.TicksPerMicrosecond));
        if (end <= start)
            throw new ValidationException("End time must be after start time at microsecond precision.");

        await EnsureRoomExistsAsync(request.RoomId, cancellationToken);
        if (await bookings.HasOverlapAsync(request.RoomId, start, end, cancellationToken))
            throw new BookingConflictException();

        var booking = new Booking(request.RoomId, title, start, end);
        await bookings.AddAsync(booking, cancellationToken);
        await bookings.SaveChangesAsync(cancellationToken);
        return ToResponse(booking);
    }

    public async Task CancelAsync(int bookingId, CancellationToken cancellationToken)
    {
        var booking = await bookings.GetByIdAsync(bookingId, cancellationToken)
            ?? throw new KeyNotFoundException($"Booking {bookingId} was not found.");
        if (booking.Status == BookingStatus.Cancelled)
            return;

        booking.Cancel();
        await bookings.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureRoomExistsAsync(int roomId, CancellationToken cancellationToken)
    {
        if (!await rooms.ExistsAsync(roomId, cancellationToken))
            throw new KeyNotFoundException($"Room {roomId} was not found.");
    }

    private static BookingResponse ToResponse(Booking booking) =>
        new(booking.Id, booking.RoomId, booking.Title, booking.StartTimeUtc, booking.EndTimeUtc, booking.Status);
}
