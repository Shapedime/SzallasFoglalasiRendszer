using Microsoft.EntityFrameworkCore;
using SzallasFoglalas.Api.Data;
using SzallasFoglalas.Api.Dtos;
using SzallasFoglalas.Api.Exceptions;
using SzallasFoglalas.Api.Models;

namespace SzallasFoglalas.Api.Services
{
    public class BookingService
    {
        private readonly AppDbContext _context;

        public BookingService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<BookingDto>> GetAll(DateOnly? from, DateOnly? to, BookingStatus? status,
            int? guestId, string? sortBy, bool desc, int page, int pageSize)
        {
            Paging.Check(page, pageSize);

            if (from != null && to != null && to <= from)
            {
                throw new BusinessRuleException("Az időszak végének később kell lennie, mint a kezdetének.");
            }

            var query = _context.Bookings.AsQueryable();

            // Az időszakba az a foglalás tartozik, amelyik legalább egy éjszakával belelóg.
            if (from != null)
            {
                query = query.Where(b => b.CheckOut > from);
            }
            if (to != null)
            {
                query = query.Where(b => b.CheckIn < to);
            }
            if (status != null)
            {
                query = query.Where(b => b.Status == status);
            }
            if (guestId != null)
            {
                query = query.Where(b => b.GuestId == guestId);
            }

            switch (sortBy?.ToLower())
            {
                case null:
                case "checkin":
                    query = desc ? query.OrderByDescending(b => b.CheckIn).ThenBy(b => b.Id) : query.OrderBy(b => b.CheckIn).ThenBy(b => b.Id);
                    break;
                case "price":
                    query = desc ? query.OrderByDescending(b => b.TotalPrice).ThenBy(b => b.Id) : query.OrderBy(b => b.TotalPrice).ThenBy(b => b.Id);
                    break;
                case "created":
                    query = desc ? query.OrderByDescending(b => b.CreatedAt).ThenBy(b => b.Id) : query.OrderBy(b => b.CreatedAt).ThenBy(b => b.Id);
                    break;
                default:
                    throw new BusinessRuleException("Rendezni csak checkin, price vagy created szerint lehet.");
            }

            int totalCount = await query.CountAsync();

            var items = await ToDto(query
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize))
                .ToListAsync();

            return new PagedResult<BookingDto>
            {
                Items = items,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<BookingDto> GetById(int id)
        {
            var booking = await ToDto(_context.Bookings.Where(b => b.Id == id)).FirstOrDefaultAsync();
            if (booking == null)
            {
                throw new NotFoundException($"Nincs {id} azonosítójú foglalás.");
            }
            return booking;
        }

        public async Task<BookingDto> Create(BookingSaveDto dto)
        {
            var booking = new Booking
            {
                Status = BookingStatus.Pending,
                CreatedAt = DateTime.Now
            };

            await Fill(booking, dto);

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();
            return await GetById(booking.Id);
        }

        public async Task<BookingDto> Update(int id, BookingSaveDto dto)
        {
            var booking = await FindBooking(id);

            if (IsClosed(booking))
            {
                throw new BusinessRuleException("Kijelentkezett vagy lemondott foglalás nem módosítható.");
            }

            await Fill(booking, dto);

            await _context.SaveChangesAsync();
            return await GetById(id);
        }

        public async Task Delete(int id)
        {
            var booking = await FindBooking(id);

            bool hasReview = await _context.Reviews.AnyAsync(r => r.BookingId == id);
            if (hasReview)
            {
                throw new ConflictException("A foglalás nem törölhető, mert tartozik hozzá értékelés.");
            }

            _context.Bookings.Remove(booking);
            await _context.SaveChangesAsync();
        }

        public Task<BookingDto> Confirm(int id)
        {
            return ChangeStatus(id, BookingStatus.Pending, BookingStatus.Confirmed,
                "Csak függő foglalást lehet megerősíteni.");
        }

        public Task<BookingDto> CheckIn(int id)
        {
            return ChangeStatus(id, BookingStatus.Confirmed, BookingStatus.CheckedIn,
                "Bejelentkezni csak megerősített foglalással lehet.");
        }

        public Task<BookingDto> CheckOut(int id)
        {
            return ChangeStatus(id, BookingStatus.CheckedIn, BookingStatus.CheckedOut,
                "Kijelentkezni csak bejelentkezés után lehet.");
        }

        public async Task<BookingDto> Cancel(int id)
        {
            var booking = await FindBooking(id);

            if (IsClosed(booking))
            {
                throw new BusinessRuleException("Lezárult foglalást nem lehet lemondani.");
            }

            var today = DateOnly.FromDateTime(DateTime.Today);
            if (today >= booking.CheckIn)
            {
                throw new BusinessRuleException("Lemondani csak az érkezés napja előtt lehet.");
            }

            booking.Status = BookingStatus.Cancelled;
            await _context.SaveChangesAsync();
            return await GetById(id);
        }

        private async Task<BookingDto> ChangeStatus(int id, BookingStatus from, BookingStatus to, string errorMessage)
        {
            var booking = await FindBooking(id);

            if (booking.Status != from)
            {
                throw new BusinessRuleException(errorMessage);
            }

            booking.Status = to;
            await _context.SaveChangesAsync();
            return await GetById(id);
        }

        private static bool IsClosed(Booking booking)
        {
            return booking.Status == BookingStatus.CheckedOut || booking.Status == BookingStatus.Cancelled;
        }

        // Ellenőrzi az adatokat, beírja a foglalásba és kiszámolja az árat.
        private async Task Fill(Booking booking, BookingSaveDto dto)
        {
            DateOnly checkIn = dto.CheckIn!.Value;
            DateOnly checkOut = dto.CheckOut!.Value;

            if (checkOut <= checkIn)
            {
                throw new BusinessRuleException("A távozás napjának később kell lennie, mint az érkezés napja.");
            }

            bool guestExists = await _context.Guests.AnyAsync(g => g.Id == dto.GuestId);
            if (!guestExists)
            {
                throw new BusinessRuleException($"Nincs {dto.GuestId} azonosítójú vendég.");
            }

            var room = await _context.Rooms
                .Include(r => r.RoomType)
                .FirstOrDefaultAsync(r => r.Id == dto.RoomId);
            if (room == null)
            {
                throw new BusinessRuleException($"Nincs {dto.RoomId} azonosítójú szoba.");
            }

            if (!room.IsActive)
            {
                throw new BusinessRuleException($"A {room.Number} számú szoba jelenleg nem foglalható.");
            }

            if (dto.GuestCount > room.RoomType!.Capacity)
            {
                throw new BusinessRuleException($"A {room.Number} számú szobában legfeljebb {room.RoomType.Capacity} fő szállhat meg.");
            }

            // A lemondott foglalás nem foglalja a szobát. Új foglalásnál a booking.Id 0, így nem zár ki semmit.
            bool overlaps = await _context.Bookings.AnyAsync(b => b.Id != booking.Id
                && b.RoomId == dto.RoomId
                && b.Status != BookingStatus.Cancelled
                && b.CheckIn < checkOut
                && b.CheckOut > checkIn);
            if (overlaps)
            {
                throw new ConflictException($"A {room.Number} számú szoba erre az időszakra már foglalt.");
            }

            booking.GuestId = dto.GuestId;
            booking.RoomId = dto.RoomId;
            booking.CheckIn = checkIn;
            booking.CheckOut = checkOut;
            booking.GuestCount = dto.GuestCount;

            int nights = checkOut.DayNumber - checkIn.DayNumber;
            booking.TotalPrice = nights * room.RoomType!.PricePerNight;
        }

        private async Task<Booking> FindBooking(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null)
            {
                throw new NotFoundException($"Nincs {id} azonosítójú foglalás.");
            }
            return booking;
        }

        private static IQueryable<BookingDto> ToDto(IQueryable<Booking> query)
        {
            return query.Select(b => new BookingDto
            {
                Id = b.Id,
                GuestId = b.GuestId,
                GuestName = b.Guest!.Name,
                RoomId = b.RoomId,
                RoomNumber = b.Room!.Number,
                CheckIn = b.CheckIn,
                CheckOut = b.CheckOut,
                GuestCount = b.GuestCount,
                TotalPrice = b.TotalPrice,
                Status = b.Status,
                CreatedAt = b.CreatedAt
            });
        }
    }
}
