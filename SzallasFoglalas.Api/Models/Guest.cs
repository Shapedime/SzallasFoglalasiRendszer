namespace SzallasFoglalas.Api.Models
{
    public class Guest
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;

        public List<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
