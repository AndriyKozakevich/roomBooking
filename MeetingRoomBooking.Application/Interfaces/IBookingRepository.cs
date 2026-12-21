using MeetingRoomBooking.Domain.Entities;

namespace MeetingRoomBooking.Application.Interfaces;

public interface IBookingRepository
{
    /// <summary>
    /// Returns active bookings overlapping any part of the UTC day, ordered by start time.
    /// The day includes midnight at its start and excludes midnight of the next day.
    /// </summary>
    Task<IReadOnlyList<Booking>> GetActiveForDateAsync(
        int roomId, DateOnly date, CancellationToken cancellationToken);

    /// <summary>
    /// Checks active bookings in the same room for StartTimeUtc &lt; endTimeUtc
    /// and EndTimeUtc &gt; startTimeUtc. Adjacent intervals are allowed.
    /// </summary>
    Task<bool> HasOverlapAsync(
        int roomId, DateTime startTimeUtc, DateTime endTimeUtc, CancellationToken cancellationToken);

    /// <summary>Returns a booking for modification regardless of status, or null if missing.</summary>
    Task<Booking?> GetByIdAsync(int bookingId, CancellationToken cancellationToken);

    Task AddAsync(Booking booking, CancellationToken cancellationToken);

    /// <summary>Persists new bookings and changes to retrieved bookings, including cancellations.</summary>
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
