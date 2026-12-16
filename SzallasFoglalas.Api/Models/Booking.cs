namespace SzallasFoglalas.Api.Models
{
    public class Booking
    {
        public int Id { get; set; }
        public int GuestId { get; set; }
        public int RoomId { get; set; }
        public DateOnly CheckIn { get; set; }
        public DateOnly CheckOut { get; set; }
        public int GuestCount { get; set; }
        public int TotalPrice { get; set; }
        public BookingStatus Status { get; set; } = BookingStatus.Pending;
        public DateTime CreatedAt { get; set; }

        public Guest? Guest { get; set; }
        public Room? Room { get; set; }
        public Review? Review { get; set; }
    }
}
