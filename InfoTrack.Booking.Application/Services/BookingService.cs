using Infotrack.Booking.Domain.Models;

using System.Globalization;

namespace Infotrack.Booking.Application.Services
{
    public class BookingService : IBookingService
    {
        private static readonly List<Infotrack.Booking.Domain.Models.Booking> Bookings = new();
        private static readonly object LockObj = new();

        private readonly TimeSpan _businessOpen = TimeSpan.FromHours(9);   // 09:00
        private readonly TimeSpan _lastStart = TimeSpan.FromHours(16);     // 16:00
        private const int MaxSimultaneous = 4;
        private const int BookingDurationMinutes = 60;

        public BookingResponse CreateBooking(string bookingTime, string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return new BookingResponse
                {
                    Success = false,
                    Error = "Name must be a non-empty string",
                    ErrorCode = BookingErrorCode.InvalidName,
                    BookingId = null
                };

            if (!TimeSpan.TryParseExact(bookingTime, "hh\\:mm", CultureInfo.InvariantCulture, out var startTime))
                return new BookingResponse
                {
                    Success = false,
                    Error = "BookingTime must be in HH:mm format (24-hour)",
                    ErrorCode = BookingErrorCode.InvalidTime,
                    BookingId = null
                };

            if (startTime < _businessOpen || startTime > _lastStart)
                return new BookingResponse
                {
                    Success = false,
                    Error = "Booking must start between 09:00 and 16:00",
                    ErrorCode = BookingErrorCode.OutOfHours,
                    BookingId = null
                };

            var today = DateTime.Today;
            var start = today.Add(startTime);
            var end = start.AddMinutes(BookingDurationMinutes);

            lock (LockObj)
            {
                int overlapping = Bookings.Count(b => Overlaps(start, end, b.Start, b.End));
                if (overlapping >= MaxSimultaneous)
                    return new BookingResponse
                    {
                        Success = false,
                        Error = "All settlement slots are booked for this time",
                        ErrorCode = BookingErrorCode.FullyBooked,
                        BookingId = null
                    };

                var booking = new Infotrack.Booking.Domain.Models.Booking
                {
                    BookingId = Guid.NewGuid(),
                    Name = name.Trim(),
                    Start = start,
                    End = end
                };

                Bookings.Add(booking);
                return new BookingResponse
                {
                    Success = true,
                    Error = null,
                    ErrorCode = BookingErrorCode.None,
                    BookingId = booking.BookingId
                };
            }
        }

        public IEnumerable<BookingDto> GetBookings()
        {
            lock (LockObj)
            {
                return Bookings.Select(b => new BookingDto
                {
                    BookingId = b.BookingId,
                    Name = b.Name,
                    BookingTime = b.Start.ToString("HH:mm")
                }).ToList();
            }
        }

        private static bool Overlaps(DateTime aStart, DateTime aEnd, DateTime bStart, DateTime bEnd)
        {
            return aStart < bEnd && bStart < aEnd;
        }
    }
}
