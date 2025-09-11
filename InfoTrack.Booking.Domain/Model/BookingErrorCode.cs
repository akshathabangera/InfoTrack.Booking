using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infotrack.Booking.Domain.Models
{
    public enum BookingErrorCode
    {
        None,           // Success
        InvalidName,    // Name is null or empty
        InvalidTime,    // Invalid time -format 24-hour
        OutOfHours,     // Booking is outside business hours
        FullyBooked     // Max simultaneous bookings reached
    }
}
