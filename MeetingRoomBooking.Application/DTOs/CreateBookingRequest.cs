namespace MeetingRoomBooking.Application.DTOs;

public sealed record CreateBookingRequest(
    int RoomId,
    string Title,
    DateTime StartTimeUtc,
    DateTime EndTimeUtc);
