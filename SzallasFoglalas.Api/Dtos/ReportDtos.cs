namespace SzallasFoglalas.Api.Dtos
{
    public class RoomTypeOccupancyDto
    {
        public int RoomTypeId { get; set; }
        public string RoomTypeName { get; set; } = string.Empty;
        public int RoomCount { get; set; }
        public int BookedRoomCount { get; set; }
        public int BookingCount { get; set; }
        public double OccupancyPercent { get; set; }
    }

    public class RoomRatingDto
    {
        public int RoomId { get; set; }
        public string RoomNumber { get; set; } = string.Empty;
        public string RoomTypeName { get; set; } = string.Empty;
        public int ReviewCount { get; set; }
        public double? AverageRating { get; set; }
    }
}
