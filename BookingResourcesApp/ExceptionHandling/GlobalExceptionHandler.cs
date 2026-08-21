using Application.DTOs.Bookings;
using Application.Exceptions;
using Microsoft.AspNetCore.Diagnostics;

namespace BookingResourcesAPI.ExceptionHandling;

public class GlobalExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        switch (exception)
        {
            case BookingConflictException conflictException:
                {
                    httpContext.Response.StatusCode = StatusCodes.Status409Conflict;

                    await httpContext.Response.WriteAsJsonAsync(
                        new BookingConflictResponse(
                            "BOOKING_CONFLICT",
                            conflictException.Message,
                            conflictException.Conflicts),
                        cancellationToken);

                    return true;
                }

            case KeyNotFoundException:
                {
                    httpContext.Response.StatusCode = StatusCodes.Status404NotFound;

                    await httpContext.Response.WriteAsJsonAsync(
                        new
                        {
                            code = "NOT_FOUND",
                            message = exception.Message
                        },
                        cancellationToken);

                    return true;
                }

            default:
                return false;
        }
    }
}