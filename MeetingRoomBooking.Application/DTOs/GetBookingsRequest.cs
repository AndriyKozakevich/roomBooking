namespace MeetingRoomBooking.Application.DTOs;

public sealed record GetBookingsRequest(int RoomId, DateOnly Date);
