using MeetingRoomBooking.API.Controllers;
using MeetingRoomBooking.Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Npgsql;

namespace MeetingRoomBooking.IntegrationTests;

internal sealed class BookingApiFactory : WebApplicationFactory<RoomsController>
{
    private readonly string database = $"booking_test_{Guid.NewGuid():N}";
    private readonly NpgsqlConnection admin;
    private readonly string connectionString;
    private bool created;

    public BookingApiFactory()
    {
        var settings = Environment.GetEnvironmentVariable("BOOKING_TEST_POSTGRES");
        if (string.IsNullOrWhiteSpace(settings))
            throw new InvalidOperationException("Set BOOKING_TEST_POSTGRES to run PostgreSQL integration tests.");

        var builder = new NpgsqlConnectionStringBuilder(settings) { Database = "postgres", Pooling = false };
        admin = new NpgsqlConnection(builder.ConnectionString);
        builder.Database = database;
        connectionString = builder.ConnectionString;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:DefaultConnection", connectionString);
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<IDbContextOptionsConfiguration<AppDbContext>>();
            services.RemoveAll<DbContextOptions<AppDbContext>>();
            services.RemoveAll<AppDbContext>();
            services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));
        });
    }

    public async Task InitializeAsync()
    {
        await admin.OpenAsync();
        await using var create = new NpgsqlCommand($"CREATE DATABASE {database}", admin);
        await create.ExecuteNonQueryAsync();
        created = true;

        await using var scope = Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        if (context.Database.GetDbConnection().Database != database)
            throw new InvalidOperationException("Refusing to migrate a non-test database.");
        await context.Database.MigrateAsync();
    }

    public override async ValueTask DisposeAsync()
    {
        try
        {
            await base.DisposeAsync();
            if (created)
            {
                await using var drop = new NpgsqlCommand($"DROP DATABASE {database}", admin);
                await drop.ExecuteNonQueryAsync();
                created = false;
            }
        }
        finally
        {
            await admin.DisposeAsync();
        }
    }
}
