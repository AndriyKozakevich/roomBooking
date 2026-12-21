# Local Docker setup

Start Docker Desktop with Linux containers. Run these commands from the repository root.

```powershell
cd MeetingRoomBooking.API
docker compose up -d --build
docker compose ps
```

Open [the booking UI](http://127.0.0.1:8080/) or [the rooms API](http://127.0.0.1:8080/api/rooms). The app serves Angular and applies EF Core migrations at startup. PostgreSQL 18 runs on the private Compose network. The first run creates a separate database with the rooms from the migrations. Existing local bookings are not imported.

For local development only. The default password is public. To override it, set `$env:BOOKING_DB_PASSWORD` to a random alphanumeric value before the first run and keep using it. Changing this variable does not reset the password in an existing volume.

Run `docker compose logs -f app` to inspect startup. Run `docker compose down` to stop and remove containers while retaining the database volume. Repeat `docker compose up -d --build` after changing source files.
