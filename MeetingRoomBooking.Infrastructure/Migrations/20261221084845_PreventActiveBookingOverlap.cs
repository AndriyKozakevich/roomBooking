using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MeetingRoomBooking.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class PreventActiveBookingOverlap : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("CREATE EXTENSION IF NOT EXISTS btree_gist;");
            // BookingStatus.Active is stored as integer 0 in this schema.
            migrationBuilder.Sql("""
                ALTER TABLE "Bookings"
                ADD CONSTRAINT "EX_Bookings_NoActiveOverlap"
                EXCLUDE USING gist (
                    "RoomId" WITH =,
                    tstzrange("StartTimeUtc", "EndTimeUtc", '[)') WITH &&
                ) WHERE ("Status" = 0);
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Other database objects may depend on btree_gist.
            migrationBuilder.Sql("""
                ALTER TABLE "Bookings" DROP CONSTRAINT "EX_Bookings_NoActiveOverlap";
                """);
        }
    }
}
