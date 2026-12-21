using MeetingRoomBooking.Domain.Enums;

namespace MeetingRoomBooking.Domain.Entities;

public class Booking
{
    public Booking(int roomId, string title, DateTime startTimeUtc, DateTime endTimeUtc)
    {
        RoomId = roomId;
        Title = title;
        StartTimeUtc = RequireUtc(startTimeUtc, nameof(startTimeUtc));
        EndTimeUtc = RequireUtc(endTimeUtc, nameof(endTimeUtc));
    }

    public int Id { get; private set; }
    public int RoomId { get; private set; }
    public Room? Room { get; private set; }
    public string Title { get; private set; }
    public DateTime StartTimeUtc { get; private set; }
    public DateTime EndTimeUtc { get; private set; }
    public BookingStatus Status { get; private set; } = BookingStatus.Active;

    public void Cancel() => Status = BookingStatus.Cancelled;

    private static DateTime RequireUtc(DateTime value, string paramName)
    {
        if (value.Kind != DateTimeKind.Utc)
            throw new ArgumentException("Time must be in UTC.", paramName);

        return value;
    }
}
