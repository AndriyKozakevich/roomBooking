# Meeting Room Booking API

**C# / .NET TAKE-HOME ASSIGNMENT — Trainee / Junior**

Build a small ASP.NET Core Web API in C# for booking meeting rooms.

## API capabilities

- List meeting rooms.
- Show a room’s active bookings for a selected date, ordered by start time. Include bookings that overlap any part of that day.
- Create a booking with a room, meeting title, start time, and end time.
- Cancel a booking, keep its record in the database, and free up its time slot.

Validate input and handle errors consistently.

## Booking rules

A booking must end after it starts. Active bookings for the same room cannot overlap. A booking may start as soon as another ends. Use UTC to determine which bookings fall on a selected date.

## Data and code

Model rooms and bookings in a relational database and seed at least two rooms. Use DTOs for requests and responses. Apply OOP and SOLID principles to keep API handling, booking rules, and data access clearly separated.

## Testing

Write 3 to 4 automated integration tests.

## Optional UI

Build a single React or Angular screen that calls the API. Let users choose a room and date, view the schedule, create a booking, and see any errors.

## README

Document the API and the tests. Explain how to set up the database, run the application, and run the tests.

If you used AI tools, include every prompt you used to implement the assignment.
