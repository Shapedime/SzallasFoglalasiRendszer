using Microsoft.EntityFrameworkCore;
using SzallasFoglalas.Api.Data;
using SzallasFoglalas.Api.Dtos;
using SzallasFoglalas.Api.Exceptions;
using SzallasFoglalas.Api.Models;

namespace SzallasFoglalas.Api.Services
{
    public class GuestService
    {
        private readonly AppDbContext _context;

        public GuestService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<GuestDto>> GetAll(string? sortBy, bool desc, int page, int pageSize)
        {
            Paging.Check(page, pageSize);

            var query = _context.Guests.AsQueryable();

            switch (sortBy?.ToLower())
            {
                case null:
                case "name":
                    query = desc ? query.OrderByDescending(g => g.Name).ThenBy(g => g.Id) : query.OrderBy(g => g.Name).ThenBy(g => g.Id);
                    break;
                case "email":
                    query = desc ? query.OrderByDescending(g => g.Email) : query.OrderBy(g => g.Email);
                    break;
                case "registered":
                    query = desc ? query.OrderByDescending(g => g.RegisteredAt).ThenBy(g => g.Id) : query.OrderBy(g => g.RegisteredAt).ThenBy(g => g.Id);
                    break;
                default:
                    throw new BusinessRuleException("Rendezni csak name, email vagy registered szerint lehet.");
            }

            int totalCount = await query.CountAsync();

            var guests = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<GuestDto>
            {
                Items = guests.Select(ToDto).ToList(),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<GuestDto> GetById(int id)
        {
            var guest = await FindGuest(id);
            return ToDto(guest);
        }

        public async Task<GuestDto> Create(GuestSaveDto dto)
        {
            string email = dto.Email.Trim().ToLower();
            await CheckEmailIsFree(email, 0);

            var guest = new Guest
            {
                Name = dto.Name,
                Email = email,
                Phone = dto.Phone,
                RegisteredAt = DateTime.Now
            };

            _context.Guests.Add(guest);
            await _context.SaveChangesAsync();
            return ToDto(guest);
        }

        public async Task<GuestDto> Update(int id, GuestSaveDto dto)
        {
            var guest = await FindGuest(id);
            string email = dto.Email.Trim().ToLower();
            await CheckEmailIsFree(email, id);

            guest.Name = dto.Name;
            guest.Email = email;
            guest.Phone = dto.Phone;

            await _context.SaveChangesAsync();
            return ToDto(guest);
        }

        public async Task Delete(int id)
        {
            var guest = await FindGuest(id);

            bool hasBookings = await _context.Bookings.AnyAsync(b => b.GuestId == id);
            if (hasBookings)
            {
                throw new ConflictException("A vendég nem törölhető, mert van foglalása.");
            }

            _context.Guests.Remove(guest);
            await _context.SaveChangesAsync();
        }

        private async Task<Guest> FindGuest(int id)
        {
            var guest = await _context.Guests.FindAsync(id);
            if (guest == null)
            {
                throw new NotFoundException($"Nincs {id} azonosítójú vendég.");
            }
            return guest;
        }

        private async Task CheckEmailIsFree(string email, int ownId)
        {
            bool taken = await _context.Guests.AnyAsync(g => g.Email == email && g.Id != ownId);
            if (taken)
            {
                throw new ConflictException($"Már van vendég ezzel az e-mail címmel: {email}");
            }
        }

        private static GuestDto ToDto(Guest guest)
        {
            return new GuestDto
            {
                Id = guest.Id,
                Name = guest.Name,
                Email = guest.Email,
                Phone = guest.Phone,
                RegisteredAt = guest.RegisteredAt
            };
        }
    }
}
