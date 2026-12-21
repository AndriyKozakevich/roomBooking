namespace MeetingRoomBooking.Domain.Entities;

public class Room
{
    public int Id { get; private set; }
    public required string Name { get; init; }
    public ICollection<Booking> Bookings { get; } = new List<Booking>();
}
