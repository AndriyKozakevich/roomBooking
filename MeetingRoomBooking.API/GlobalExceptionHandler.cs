using System.ComponentModel.DataAnnotations;
using MeetingRoomBooking.Application.Exceptions;
using Microsoft.AspNetCore.Diagnostics;

namespace MeetingRoomBooking.API;

public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var (status, detail) = exception switch
        {
            ValidationException => (StatusCodes.Status400BadRequest, exception.Message),
            KeyNotFoundException => (StatusCodes.Status404NotFound, "The requested room or booking was not found."),
            BookingConflictException => (StatusCodes.Status409Conflict, exception.Message),
            _ => (StatusCodes.Status500InternalServerError, "An unexpected server error occurred.")
        };

        if (status == StatusCodes.Status500InternalServerError)
            logger.LogError(exception, "Unhandled request failure {TraceId}", httpContext.TraceIdentifier);

        await Results.Problem(statusCode: status, detail: detail).ExecuteAsync(httpContext);
        return true;
    }
}
