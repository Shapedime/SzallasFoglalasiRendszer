namespace SzallasFoglalas.Api.Dtos
{
    public class RevenueDto
    {
        public DateOnly From { get; set; }
        public DateOnly To { get; set; }
        public int BookingCount { get; set; }
        public int TotalRevenue { get; set; }
        public List<MonthlyRevenueDto> Months { get; set; } = new List<MonthlyRevenueDto>();
    }

    public class MonthlyRevenueDto
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public int BookingCount { get; set; }
        public int Revenue { get; set; }
    }

    public class TopGuestDto
    {
        public int GuestId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int BookingCount { get; set; }
        public int TotalSpent { get; set; }
    }
}
