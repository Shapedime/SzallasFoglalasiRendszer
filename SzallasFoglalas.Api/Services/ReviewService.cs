using Microsoft.EntityFrameworkCore;
using SzallasFoglalas.Api.Data;
using SzallasFoglalas.Api.Dtos;
using SzallasFoglalas.Api.Exceptions;
using SzallasFoglalas.Api.Models;

namespace SzallasFoglalas.Api.Services
{
    public class ReviewService
    {
        private readonly AppDbContext _context;

        public ReviewService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<ReviewDto>> GetAll(int? roomId, string? sortBy, bool desc, int page, int pageSize)
        {
            Paging.Check(page, pageSize);

            var query = _context.Reviews.AsQueryable();

            if (roomId != null)
            {
                query = query.Where(r => r.Booking!.RoomId == roomId);
            }

            switch (sortBy?.ToLower())
            {
                case null:
                    query = query.OrderByDescending(r => r.CreatedOn).ThenByDescending(r => r.Id);
                    break;
                case "created":
                    query = desc ? query.OrderByDescending(r => r.CreatedOn).ThenBy(r => r.Id) : query.OrderBy(r => r.CreatedOn).ThenBy(r => r.Id);
                    break;
                case "rating":
                    query = desc ? query.OrderByDescending(r => r.Rating).ThenBy(r => r.Id) : query.OrderBy(r => r.Rating).ThenBy(r => r.Id);
                    break;
                default:
                    throw new BusinessRuleException("Rendezni csak created vagy rating szerint lehet.");
            }

            int totalCount = await query.CountAsync();

            var items = await ToDto(query
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize))
                .ToListAsync();

            return new PagedResult<ReviewDto>
            {
                Items = items,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<ReviewDto> GetById(int id)
        {
            var review = await ToDto(_context.Reviews.Where(r => r.Id == id)).FirstOrDefaultAsync();
            if (review == null)
            {
                throw new NotFoundException($"Nincs {id} azonosítójú értékelés.");
            }
            return review;
        }

        public async Task<ReviewDto> Create(ReviewSaveDto dto)
        {
            var booking = await _context.Bookings.FindAsync(dto.BookingId);
            if (booking == null)
            {
                throw new BusinessRuleException($"Nincs {dto.BookingId} azonosítójú foglalás.");
            }

            if (booking.Status != BookingStatus.CheckedOut)
            {
                throw new BusinessRuleException("Értékelni csak kijelentkezett foglalást lehet.");
            }

            bool alreadyReviewed = await _context.Reviews.AnyAsync(r => r.BookingId == dto.BookingId);
            if (alreadyReviewed)
            {
                throw new ConflictException("Ehhez a foglaláshoz már tartozik értékelés.");
            }

            var review = new Review
            {
                BookingId = dto.BookingId,
                Rating = dto.Rating,
                Comment = dto.Comment,
                CreatedOn = DateOnly.FromDateTime(DateTime.Today)
            };

            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();
            return await GetById(review.Id);
        }

        private static IQueryable<ReviewDto> ToDto(IQueryable<Review> query)
        {
            return query.Select(r => new ReviewDto
            {
                Id = r.Id,
                BookingId = r.BookingId,
                GuestName = r.Booking!.Guest!.Name,
                RoomNumber = r.Booking.Room!.Number,
                Rating = r.Rating,
                Comment = r.Comment,
                CreatedOn = r.CreatedOn
            });
        }
    }
}
