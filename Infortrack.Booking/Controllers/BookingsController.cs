using Microsoft.AspNetCore.Mvc;
using Infotrack.Booking.Domain.Models;
using Infotrack.Booking.Application.Services;

namespace Infotrack.Booking.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookingsController : ControllerBase
    {
        private readonly IBookingService _bookingService;

        public BookingsController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        [HttpPost]
        public IActionResult CreateBooking([FromBody] BookingRequest request)
        {
            if (request == null)
                return BadRequest(new { error = "Request body is required" });

            var bookingResponse = _bookingService.CreateBooking(request.BookingTime, request.Name);

            if (!bookingResponse.Success)
            {
                if (bookingResponse.ErrorCode == BookingErrorCode.FullyBooked) return Conflict(new { bookingResponse.Error });
                return BadRequest(new { bookingResponse.Error });
            }

            return Ok(new { bookingResponse.BookingId });
        }

        [HttpGet]
        public IActionResult GetBookings()
        {
            var list = _bookingService.GetBookings();
            return Ok(list);
        }
    }
}
