namespace Infotrack.Booking.Domain.Models
{
    public class Booking
    {
        public Guid BookingId { get; set; }
        public string Name { get; set; }
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
    }
}