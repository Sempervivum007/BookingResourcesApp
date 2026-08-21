using Application.DTOs.Bookings;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BookingResourcesAPI.Controllers
{
    [ApiController]
    [Route("api/bookings")]
    public class BookingsController : ControllerBase
    {
        private readonly IBookingService _bookingService;

        public BookingsController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        [HttpPost]
        public async Task<ActionResult<BookingResponse>> Create(CreateBookingRequest request,
            CancellationToken cancellationToken)
        {
            var booking = await _bookingService.CreateAsync(request, cancellationToken);

            return CreatedAtAction(nameof(GetById), new { id = booking.Id }, booking);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<BookingResponse>> GetById(Guid id, CancellationToken cancellationToken)
        {
            var booking = await _bookingService.GetByIdAsync(id, cancellationToken);

            if (booking is null)
                return NotFound();

            return Ok(booking);
        }

        [HttpGet]
        public async Task<ActionResult<IReadOnlyCollection<BookingResponse>>> GetAll(
            [FromQuery] Guid? resourceId,
            [FromQuery] DateTime? date,
            [FromQuery] string? status,
            CancellationToken cancellationToken)
        {
            var bookings = await _bookingService.GetAllAsync(resourceId, date, status, cancellationToken);

            return Ok(bookings);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Cancel(Guid id, CancellationToken cancellationToken)
        {
            var cancelled = await _bookingService.CancelAsync(id, cancellationToken);

            if (!cancelled)
                return NotFound();

            return NoContent();
        }
    }
}