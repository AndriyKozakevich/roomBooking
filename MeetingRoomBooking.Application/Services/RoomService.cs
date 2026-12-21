using MeetingRoomBooking.Application.DTOs;
using MeetingRoomBooking.Application.Interfaces;

namespace MeetingRoomBooking.Application.Services;

public sealed class RoomService(IRoomRepository rooms)
{
    public async Task<IReadOnlyList<RoomResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        var entities = await rooms.GetAllAsync(cancellationToken);
        return entities.Select(room => new RoomResponse(room.Id, room.Name)).ToArray();
    }
}
