namespace SzallasFoglalas.Api.Models
{
    public class RoomType
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Capacity { get; set; }
        public int PricePerNight { get; set; }
        public string? Description { get; set; }

        public List<Room> Rooms { get; set; } = new List<Room>();
    }
}
