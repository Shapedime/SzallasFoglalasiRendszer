using Microsoft.EntityFrameworkCore;
using SzallasFoglalas.Api.Data;
using SzallasFoglalas.Api.Dtos;
using SzallasFoglalas.Api.Exceptions;
using SzallasFoglalas.Api.Models;

namespace SzallasFoglalas.Api.Services
{
    public class ReportService
    {
        private readonly AppDbContext _context;

        public ReportService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<RoomTypeOccupancyDto>> GetOccupancyByRoomType(DateOnly from, DateOnly to)
        {
            if (to <= from)
            {
                throw new BusinessRuleException("Az időszak végének később kell lennie, mint a kezdetének.");
            }

            var result = await _context.RoomTypes
                .OrderBy(t => t.Name)
                .Select(t => new RoomTypeOccupancyDto
                {
                    RoomTypeId = t.Id,
                    RoomTypeName = t.Name,
                    RoomCount = t.Rooms.Count,
                    BookedRoomCount = t.Rooms.Count(r => r.Bookings.Any(b => b.Status != BookingStatus.Cancelled
                        && b.CheckIn < to
                        && b.CheckOut > from)),
                    BookingCount = t.Rooms.SelectMany(r => r.Bookings).Count(b => b.Status != BookingStatus.Cancelled
                        && b.CheckIn < to
                        && b.CheckOut > from)
                })
                .ToListAsync();

            foreach (var item in result)
            {
                if (item.RoomCount > 0)
                {
                    item.OccupancyPercent = Math.Round(item.BookedRoomCount * 100.0 / item.RoomCount, 1);
                }
            }

            return result;
        }

        public async Task<List<RoomRatingDto>> GetAverageRatingByRoom()
        {
            return await _context.Rooms
                .Select(r => new RoomRatingDto
                {
                    RoomId = r.Id,
                    RoomNumber = r.Number,
                    RoomTypeName = r.RoomType!.Name,
                    ReviewCount = r.Bookings.Count(b => b.Review != null),
                    AverageRating = r.Bookings
                        .Where(b => b.Review != null)
                        .Average(b => (double?)b.Review!.Rating)
                })
                .OrderByDescending(x => x.AverageRating)
                .ThenBy(x => x.RoomNumber)
                .ToListAsync();
        }

        // A lemondott foglalás nem számít bevételnek. Az érkezés napja dönti el az időszakot.
        public async Task<RevenueDto> GetRevenue(DateOnly from, DateOnly to)
        {
            if (to <= from)
            {
                throw new BusinessRuleException("Az időszak végének később kell lennie, mint a kezdetének.");
            }

            var bookings = await _context.Bookings
                .Where(b => b.Status != BookingStatus.Cancelled && b.CheckIn >= from && b.CheckIn < to)
                .Select(b => new { b.CheckIn, b.TotalPrice })
                .ToListAsync();

            return new RevenueDto
            {
                From = from,
                To = to,
                BookingCount = bookings.Count,
                TotalRevenue = bookings.Sum(b => b.TotalPrice),
                Months = bookings
                    .GroupBy(b => new { b.CheckIn.Year, b.CheckIn.Month })
                    .OrderBy(g => g.Key.Year)
                    .ThenBy(g => g.Key.Month)
                    .Select(g => new MonthlyRevenueDto
                    {
                        Year = g.Key.Year,
                        Month = g.Key.Month,
                        BookingCount = g.Count(),
                        Revenue = g.Sum(b => b.TotalPrice)
                    })
                    .ToList()
            };
        }

        public async Task<List<TopGuestDto>> GetTopGuests(int limit)
        {
            if (limit < 1 || limit > 50)
            {
                throw new BusinessRuleException("A limit 1 és 50 között lehet.");
            }

            return await _context.Guests
                .Select(g => new TopGuestDto
                {
                    GuestId = g.Id,
                    Name = g.Name,
                    Email = g.Email,
                    BookingCount = g.Bookings.Count(b => b.Status != BookingStatus.Cancelled),
                    TotalSpent = g.Bookings
                        .Where(b => b.Status != BookingStatus.Cancelled)
                        .Sum(b => b.TotalPrice)
                })
                .Where(x => x.BookingCount > 0)
                .OrderByDescending(x => x.BookingCount)
                .ThenByDescending(x => x.TotalSpent)
                .ThenBy(x => x.Name)
                .Take(limit)
                .ToListAsync();
        }
    }
}
