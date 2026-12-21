namespace MeetingRoomBooking.Application.Exceptions;

public sealed class BookingConflictException(Exception? innerException = null)
    : Exception("The room is already booked for this time interval.", innerException);
