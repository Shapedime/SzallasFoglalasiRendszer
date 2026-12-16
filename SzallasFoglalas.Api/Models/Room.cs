namespace SzallasFoglalas.Api.Models
{
    public class Room
    {
        public int Id { get; set; }
        public string Number { get; set; } = string.Empty;
        public int Floor { get; set; }
        public int RoomTypeId { get; set; }
        public bool IsActive { get; set; } = true;

        public RoomType? RoomType { get; set; }
        public List<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
