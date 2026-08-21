using Application.DTOs.Bookings;
using Application.Exceptions;
using Application.Interfaces;
using BookingResourcesApp.Domain.Entities;
using BookingResourcesApp.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Infrastructure.Services;

public class BookingService : IBookingService
{
    private readonly AppDbContext _dbContext;

    public BookingService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<BookingResponse> CreateAsync(CreateBookingRequest request, CancellationToken cancellationToken)
    {
        var resourceExists = await _dbContext.Resources
            .AnyAsync(x => x.Id == request.ResourceId && x.IsActive, cancellationToken);

        if (!resourceExists)
            throw new KeyNotFoundException("Resource not found.");

        await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);

        await _dbContext.Database.ExecuteSqlInterpolatedAsync(
            $"""
            SELECT pg_advisory_xact_lock(
                hashtextextended({request.ResourceId.ToString()}, 0)
            );
            """, cancellationToken);

        var conflicts = await FindConflictsAsync(
            request.ResourceId,
            request.StartTime,
            request.EndTime,
            cancellationToken);

        if (conflicts.Count > 0)
        {
            throw new BookingConflictException(conflicts);
        }

        var booking = new Booking(
            request.ResourceId,
            request.UserName,
            request.StartTime,
            request.EndTime,
            request.Priority);

        _dbContext.Bookings.Add(booking);

        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (IsExclusionConstraintViolation(ex))
        {
            await transaction.RollbackAsync(cancellationToken);

            _dbContext.Entry(booking).State = EntityState.Detached;

            var actualConflicts = await FindConflictsAsync(
                request.ResourceId,
                request.StartTime,
                request.EndTime,
                cancellationToken);

            throw new BookingConflictException(actualConflicts);
        }

        return Map(booking);
    }
    private async Task<IReadOnlyCollection<ConflictingBookingResponse>>FindConflictsAsync(Guid resourceId,
        DateTime startTime, DateTime endTime, CancellationToken cancellationToken, Guid? excludeBookingId = null)
    {
        var query = _dbContext.Bookings
            .AsNoTracking()
            .Where(x =>
                x.ResourceId == resourceId &&
                x.Status == BookingStatus.Confirmed &&
                x.StartTime < endTime &&
                x.EndTime > startTime);

        if (excludeBookingId.HasValue)
        {
            query = query.Where(
                x => x.Id != excludeBookingId.Value);
        }

        return await query.Select(x => new ConflictingBookingResponse(
                x.Id,
                x.UserName,
                x.StartTime,
                x.EndTime)
        ).ToListAsync(cancellationToken);
    }

    private static bool IsExclusionConstraintViolation(
        DbUpdateException exception)
    {
        return exception.InnerException is PostgresException postgresException
               && postgresException.SqlState ==
                  PostgresErrorCodes.ExclusionViolation;
    }

    private static BookingResponse Map(Booking booking)
    {
        return new BookingResponse(
            booking.Id,
            booking.ResourceId,
            booking.UserName,
            booking.StartTime,
            booking.EndTime,
            booking.Status,
            booking.Priority,
            booking.CreatedAt,
            booking.UpdatedAt);
    }

    public async Task<BookingResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _dbContext.Bookings
        .AsNoTracking()
        .Where(x => x.Id == id)
        .Select(x => new BookingResponse(
            x.Id,
            x.ResourceId,
            x.UserName,
            x.StartTime,
            x.EndTime,
            x.Status,
            x.Priority,
            x.CreatedAt,
            x.UpdatedAt))
        .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<bool> CancelAsync(Guid id, CancellationToken cancellationToken)
    {
        var booking = await _dbContext.Bookings.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (booking is null)
            return false;

        booking.Cancel();

        await _dbContext.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<BookingResponse> RescheduleAsync(Guid id, RescheduleBookingRequest request, CancellationToken cancellationToken)
    {
        var booking = await _dbContext.Bookings.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (booking is null)
            throw new KeyNotFoundException("Booking not found.");

        booking.Reschedule(request.StartTime, request.EndTime);

        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex)
            when (IsExclusionConstraintViolation(ex))
        {
            await _dbContext.Entry(booking).ReloadAsync(cancellationToken);

            var conflicts = await FindConflictsAsync(booking.ResourceId,
                request.StartTime, request.EndTime, cancellationToken, booking.Id);

            throw new BookingConflictException(conflicts);
        }

        return Map(booking);
    }

    public async Task<IReadOnlyCollection<BookingResponse>> GetAllAsync(Guid? resourceId,
        DateTime? date, string? status, CancellationToken cancellationToken)
    {
        var query = _dbContext.Bookings
            .AsNoTracking()
            .AsQueryable();

        if (resourceId.HasValue)
        {
            query = query.Where(
                x => x.ResourceId == resourceId.Value);
        }

        if (date.HasValue)
        {
            var dayStart = date.Value.Date;
            var dayEnd = dayStart.AddDays(1);

            query = query.Where(
                x => x.StartTime < dayEnd &&
                     x.EndTime > dayStart);
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            if (Enum.TryParse<BookingStatus>(
                    status,
                    true,
                    out var bookingStatus))
            {
                query = query.Where(
                    x => x.Status == bookingStatus);
            }
        }

        return await query
            .OrderBy(x => x.StartTime)
            .Select(x => new BookingResponse(
                x.Id,
                x.ResourceId,
                x.UserName,
                x.StartTime,
                x.EndTime,
                x.Status,
                x.Priority,
                x.CreatedAt,
                x.UpdatedAt))
            .ToListAsync(cancellationToken);
    }
}