# Meeting Room Booking

An Angular app and ASP.NET Core 10 API for viewing daily room schedules, booking meetings, and cancelling reservations. Entity Framework Core stores rooms and bookings in PostgreSQL.

## API

| Method | Endpoint | Description |
| --- | --- | --- |
| GET | `/api/rooms` | List all rooms. |
| GET | `/api/rooms/{roomId}/bookings?date=YYYY-MM-DD` | List active bookings that overlap the UTC day, ordered by start time. |
| POST | `/api/bookings` | Create a booking and return `201 Created`. |
| DELETE | `/api/bookings/{id}` | Cancel a booking and free the slot while keeping the record. |

Example request body for `POST /api/bookings`

```json
{
  "roomId": -1,
  "title": "Team meeting",
  "startTimeUtc": "2027-01-15T09:00:00Z",
  "endTimeUtc": "2027-01-15T10:00:00Z"
}
```

The end time must be after the start time. Back-to-back bookings are allowed. Overlapping bookings for the same room return `409 Conflict`.

## Start with Docker Compose

Start Docker Desktop in Linux container mode. From the repository root, run these commands in PowerShell.

```powershell
cd MeetingRoomBooking.API
docker compose up -d --build
```

Compose starts PostgreSQL. The API applies migrations and seeds the initial rooms automatically. Open <http://127.0.0.1:8080/>.

## Run integration tests

Four tests cover successful booking, overlap rejection, back-to-back bookings, and rebooking after cancellation. They use temporary PostgreSQL databases.

Keep Compose running and use the same terminal. This command assumes the default database credentials.9

```powershell
docker run --rm --network meeting-room-booking_default `
  -v "$(Resolve-Path ..):/src" -w /src `
  -e "BOOKING_TEST_POSTGRES=Host=db;Username=booking_app;Password=local_booking_only" `
  mcr.microsoft.com/dotnet/sdk:10.0 dotnet test MeetingRoomBooking.IntegrationTests --artifacts-path /tmp/tests
```

## Stop the app and database

```powershell
docker compose down
```

The database volume is preserved.

## AI usage

See [AI prompts](AI_PROMPTS.md).
