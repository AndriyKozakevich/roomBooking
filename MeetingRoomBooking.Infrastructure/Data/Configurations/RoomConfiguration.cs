using MeetingRoomBooking.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MeetingRoomBooking.Infrastructure.Data.Configurations;

internal sealed class RoomConfiguration : IEntityTypeConfiguration<Room>
{
    public void Configure(EntityTypeBuilder<Room> builder)
    {
        builder.HasKey(room => room.Id);
        builder.Property(room => room.Name).IsRequired().HasMaxLength(100);

        // Keep seed keys outside the positive identity sequence.
        builder.HasData(
            new { Id = -1, Name = "Meeting Room A" },
            new { Id = -2, Name = "Meeting Room B" });
    }
}
