using MeetingRoomBooking.Domain.Enums;

namespace MeetingRoomBooking.Application.DTOs;

public sealed record BookingResponse(
    int Id,
    int RoomId,
    string Title,
    DateTime StartTimeUtc,
    DateTime EndTimeUtc,
    BookingStatus Status);
