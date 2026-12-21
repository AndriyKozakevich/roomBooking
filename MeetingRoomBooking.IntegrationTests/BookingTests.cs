using System.Net;
using System.Net.Http.Json;
using MeetingRoomBooking.Application.DTOs;
using MeetingRoomBooking.Domain.Enums;
using MeetingRoomBooking.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace MeetingRoomBooking.IntegrationTests;

public sealed class BookingTests : IAsyncLifetime
{
    private readonly BookingApiFactory factory = new();
    private HttpClient client = null!;
    private CreateBookingRequest request = null!;

    public async Task InitializeAsync()
    {
        await factory.InitializeAsync();
        client = factory.CreateClient(new() { BaseAddress = new Uri("https://localhost") });
        var rooms = await client.GetFromJsonAsync<RoomResponse[]>("/api/rooms");
        Assert.NotNull(rooms);
        Assert.NotEmpty(rooms);
        var start = new DateTime(2031, 2, 1, 10, 0, 0, DateTimeKind.Utc);
        request = new(rooms[0].Id, "Planning", start, start.AddHours(1));
    }

    public Task DisposeAsync() => factory.DisposeAsync().AsTask();

    private Task<HttpResponseMessage> CreateAsync(CreateBookingRequest body) =>
        client.PostAsJsonAsync("/api/bookings", body);

    private async Task<BookingResponse[]> GetScheduleAsync(DateTime utcDate)
    {
        var url = FormattableString.Invariant(
            $"/api/rooms/{request.RoomId}/bookings?date={utcDate:yyyy-MM-dd}");
        var schedule = await client.GetFromJsonAsync<BookingResponse[]>(url);
        Assert.NotNull(schedule);
        return schedule;
    }

    [Fact]
    public async Task CreateBooking_ValidRequest_ReturnsCreated()
    {
        // Arrange
        var midnight = request.StartTimeUtc.Date.AddDays(1);
        var expected = request with
        {
            StartTimeUtc = midnight.AddMinutes(-30),
            EndTimeUtc = midnight.AddMinutes(30)
        };

        // Act
        using var response = await CreateAsync(expected);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var booking = await response.Content.ReadFromJsonAsync<BookingResponse>();
        Assert.NotNull(booking);
        Assert.True(booking.Id > 0);
        Assert.Equal(new BookingResponse(booking.Id, expected.RoomId, expected.Title,
            expected.StartTimeUtc, expected.EndTimeUtc, BookingStatus.Active), booking);
        Assert.Equal(booking, Assert.Single(await GetScheduleAsync(expected.StartTimeUtc)));
        Assert.Equal(booking, Assert.Single(await GetScheduleAsync(expected.EndTimeUtc)));
    }

    [Fact]
    public async Task CreateBooking_OverlappingRequests_ReturnsConflict()
    {
        // Arrange
        var other = request with { Title = "Review" };

        // Act
        var responses = await Task.WhenAll(CreateAsync(request), CreateAsync(other));
        using var first = responses[0];
        using var second = responses[1];

        // Assert
        Assert.Equal(new[] { HttpStatusCode.Created, HttpStatusCode.Conflict },
            responses.Select(response => response.StatusCode).Order());
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        Assert.Equal(1, await db.Bookings.CountAsync(b => b.RoomId == request.RoomId &&
            b.StartTimeUtc == request.StartTimeUtc && b.EndTimeUtc == request.EndTimeUtc &&
            b.Status == BookingStatus.Active));
    }

    [Fact]
    public async Task CreateBooking_AdjacentTimeSlots_ReturnsCreated()
    {
        // Arrange
        var next = request with { StartTimeUtc = request.EndTimeUtc, EndTimeUtc = request.EndTimeUtc.AddHours(1) };

        // Act
        using var first = await CreateAsync(request);
        using var second = await CreateAsync(next);

        // Assert
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
    }

    [Fact]
    public async Task CancelBooking_ReleasesTimeSlot()
    {
        // Arrange
        using var original = await CreateAsync(request);
        Assert.Equal(HttpStatusCode.Created, original.StatusCode);
        var booking = await original.Content.ReadFromJsonAsync<BookingResponse>();
        Assert.NotNull(booking);

        // Act
        using var cancellation = await client.DeleteAsync($"/api/bookings/{booking.Id}");
        var schedule = await GetScheduleAsync(request.StartTimeUtc);
        using var replacement = await CreateAsync(request);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, cancellation.StatusCode);
        Assert.Empty(schedule);
        Assert.Equal(HttpStatusCode.Created, replacement.StatusCode);
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var saved = await db.Bookings.AsNoTracking().SingleAsync(b => b.Id == booking.Id);
        Assert.Equal(BookingStatus.Cancelled, saved.Status);
    }
}
