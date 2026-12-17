using System.ComponentModel.DataAnnotations;
using SzallasFoglalas.Api.Models;

namespace SzallasFoglalas.Api.Dtos
{
    public class BookingDto
    {
        public int Id { get; set; }
        public int GuestId { get; set; }
        public string GuestName { get; set; } = string.Empty;
        public int RoomId { get; set; }
        public string RoomNumber { get; set; } = string.Empty;
        public DateOnly CheckIn { get; set; }
        public DateOnly CheckOut { get; set; }
        public int GuestCount { get; set; }
        public int TotalPrice { get; set; }
        public BookingStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    // Az árat és az állapotot nem a kliens adja meg.
    public class BookingSaveDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "A vendég megadása kötelező.")]
        public int GuestId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "A szoba megadása kötelező.")]
        public int RoomId { get; set; }

        [Required(ErrorMessage = "Az érkezés napja kötelező.")]
        public DateOnly? CheckIn { get; set; }

        [Required(ErrorMessage = "A távozás napja kötelező.")]
        public DateOnly? CheckOut { get; set; }

        [Range(1, 10, ErrorMessage = "A létszám 1 és 10 között lehet.")]
        public int GuestCount { get; set; }
    }
}
