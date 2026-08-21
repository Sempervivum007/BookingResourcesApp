using Application.DTOs.Bookings;
using Application.DTOs.Resources;
using BookingResourcesApp.Domain.Enums;
using FluentAssertions;
using Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;
using Tests.Infrastructure;

namespace Tests;

public class BookingConcurrencyTests : IClassFixture<BookingApiFactory>
{
    private readonly BookingApiFactory _factory;

    public BookingConcurrencyTests(BookingApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Parallel_requests_for_same_slot_should_confirm_exactly_one()
    {
        // Arrange
        var client = _factory.CreateClient();

        var resourceRequest = new CreateResourceRequest("Concurrency Test Room", "MeetingRoom", 10);
        var resourceResponse = await client.PostAsJsonAsync("/api/resources", resourceRequest);

        resourceResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var resource = await resourceResponse.Content.ReadFromJsonAsync<ResourceResponse>();
        resource.Should().NotBeNull();

        var startTime = DateTime.UtcNow.Date.AddDays(1).AddHours(10);
        var endTime = startTime.AddHours(1);

        const int requestCount = 50;

        var tasks = Enumerable
            .Range(1, requestCount)
            .Select(i =>
            {
                var request = new CreateBookingRequest(
                    resource!.Id,
                    $"User {i}",
                    startTime,
                    endTime,
                    0);

                return client.PostAsJsonAsync("/api/bookings", request);
            }
            ).ToArray();

        // Act
        var responses = await Task.WhenAll(tasks);

        // Assert
        var createdCount  = responses.Count(x => x.StatusCode == HttpStatusCode.Created);
        var conflictCount = responses.Count(x => x.StatusCode == HttpStatusCode.Conflict);

        createdCount.Should().Be(1);
        conflictCount.Should().Be(requestCount - 1);

        using var scope = _factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var confirmedBookings = await dbContext.Bookings.AsNoTracking()
                .CountAsync(x =>
                    x.ResourceId == resource!.Id &&
                    x.Status == BookingStatus.Confirmed);

        confirmedBookings.Should().Be(1);
    }
}