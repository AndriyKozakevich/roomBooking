using MeetingRoomBooking.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MeetingRoomBooking.Infrastructure.Data.Configurations;

internal sealed class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> builder)
    {
        builder.HasKey(booking => booking.Id);
        builder.Property(booking => booking.Title).IsRequired().HasMaxLength(200);
        builder.Property(booking => booking.Status).IsRequired();
        builder.Property(booking => booking.StartTimeUtc).HasColumnType("timestamp with time zone");
        builder.Property(booking => booking.EndTimeUtc).HasColumnType("timestamp with time zone");

        builder.HasOne(booking => booking.Room)
            .WithMany(room => room.Bookings)
            .HasForeignKey(booking => booking.RoomId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.ToTable(table => table.HasCheckConstraint(
            "CK_Bookings_EndAfterStart", "\"EndTimeUtc\" > \"StartTimeUtc\""));

        builder.HasIndex(booking => new { booking.RoomId, booking.Status, booking.StartTimeUtc });
        builder.HasIndex(booking => new { booking.RoomId, booking.Status, booking.EndTimeUtc });
    }
}
