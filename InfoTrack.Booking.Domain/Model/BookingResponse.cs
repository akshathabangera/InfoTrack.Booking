using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infotrack.Booking.Domain.Models
{
    public class BookingResponse
    {
        public bool Success { get; set; }
        public string Error { get; set; } // null if successful
        public BookingErrorCode  ErrorCode { get; set; }  //Null if successful and will have respective error codes 
        public Guid? BookingId { get; set; } // null if failed
    }
}
