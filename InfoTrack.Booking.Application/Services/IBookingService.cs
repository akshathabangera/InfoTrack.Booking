using Infotrack.Booking.Domain.Models;

namespace Infotrack.Booking.Application.Services
{
    public interface IBookingService
    {
       BookingResponse CreateBooking(string bookingTime, string name);
        IEnumerable<BookingDto> GetBookings();
    }
}
