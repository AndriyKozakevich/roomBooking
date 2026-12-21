using MeetingRoomBooking.Domain.Entities;

namespace MeetingRoomBooking.Application.Interfaces;

public interface IRoomRepository
{
    Task<IReadOnlyList<Room>> GetAllAsync(CancellationToken cancellationToken);

    Task<bool> ExistsAsync(int roomId, CancellationToken cancellationToken);
}
