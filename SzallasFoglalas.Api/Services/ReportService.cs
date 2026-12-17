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
    }
}
