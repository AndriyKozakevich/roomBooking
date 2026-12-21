using MeetingRoomBooking.Application.Interfaces;
using MeetingRoomBooking.Domain.Entities;
using MeetingRoomBooking.Domain.Enums;
using MeetingRoomBooking.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace MeetingRoomBooking.Infrastructure.Repositories;

internal sealed class BookingRepository(AppDbContext context) : IBookingRepository
{
    public async Task<IReadOnlyList<Booking>> GetActiveForDateAsync(
        int roomId, DateOnly date, CancellationToken cancellationToken)
    {
        var startUtc = date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var endUtc = date == DateOnly.MaxValue
            ? DateTime.SpecifyKind(DateTime.MaxValue, DateTimeKind.Utc)
            : startUtc.AddDays(1);

        return await ActiveOverlapping(roomId, startUtc, endUtc)
            .OrderBy(booking => booking.StartTimeUtc)
            .ToListAsync(cancellationToken);
    }

    public Task<bool> HasOverlapAsync(
        int roomId, DateTime startTimeUtc, DateTime endTimeUtc, CancellationToken cancellationToken) =>
        ActiveOverlapping(roomId, startTimeUtc, endTimeUtc).AnyAsync(cancellationToken);

    private IQueryable<Booking> ActiveOverlapping(int roomId, DateTime startUtc, DateTime endUtc) =>
        context.Bookings.AsNoTracking().Where(booking =>
            booking.RoomId == roomId &&
            booking.Status == BookingStatus.Active &&
            booking.StartTimeUtc < endUtc &&
            booking.EndTimeUtc > startUtc);

    public Task<Booking?> GetByIdAsync(int bookingId, CancellationToken cancellationToken) =>
        context.Bookings.FirstOrDefaultAsync(booking => booking.Id == bookingId, cancellationToken);

    public async Task AddAsync(Booking booking, CancellationToken cancellationToken) =>
        await context.Bookings.AddAsync(booking, cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken) =>
        context.SaveChangesAsync(cancellationToken);
}
