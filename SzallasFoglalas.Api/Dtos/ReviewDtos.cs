using System.ComponentModel.DataAnnotations;

namespace SzallasFoglalas.Api.Dtos
{
    public class ReviewDto
    {
        public int Id { get; set; }
        public int BookingId { get; set; }
        public string GuestName { get; set; } = string.Empty;
        public string RoomNumber { get; set; } = string.Empty;
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public DateOnly CreatedOn { get; set; }
    }

    public class ReviewSaveDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "A foglalás megadása kötelező.")]
        public int BookingId { get; set; }

        [Range(1, 5, ErrorMessage = "A pontszám 1 és 5 között lehet.")]
        public int Rating { get; set; }

        [MaxLength(1000, ErrorMessage = "A megjegyzés legfeljebb 1000 karakter lehet.")]
        public string? Comment { get; set; }
    }
}
