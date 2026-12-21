using MeetingRoomBooking.Application.Interfaces;
using MeetingRoomBooking.Domain.Entities;
using MeetingRoomBooking.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace MeetingRoomBooking.Infrastructure.Repositories;

internal sealed class RoomRepository(AppDbContext context) : IRoomRepository
{
    public async Task<IReadOnlyList<Room>> GetAllAsync(CancellationToken cancellationToken) =>
        await context.Rooms.AsNoTracking()
            .OrderBy(room => room.Name)
            .ToListAsync(cancellationToken);

    public Task<bool> ExistsAsync(int roomId, CancellationToken cancellationToken) =>
        context.Rooms.AsNoTracking().AnyAsync(room => room.Id == roomId, cancellationToken);
}
