using Microsoft.EntityFrameworkCore;
using SzallasFoglalas.Api.Data;
using SzallasFoglalas.Api.Dtos;
using SzallasFoglalas.Api.Exceptions;
using SzallasFoglalas.Api.Models;

namespace SzallasFoglalas.Api.Services
{
    public class RoomService
    {
        private readonly AppDbContext _context;

        public RoomService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<RoomDto>> GetAll(int? roomTypeId, bool? isActive, string? sortBy, bool desc, int page, int pageSize)
        {
            CheckPaging(page, pageSize);

            var query = _context.Rooms.AsQueryable();

            if (roomTypeId != null)
            {
                query = query.Where(r => r.RoomTypeId == roomTypeId);
            }
            if (isActive != null)
            {
                query = query.Where(r => r.IsActive == isActive);
            }

            switch (sortBy?.ToLower())
            {
                case null:
                case "number":
                    query = desc ? query.OrderByDescending(r => r.Number) : query.OrderBy(r => r.Number);
                    break;
                case "floor":
                    query = desc ? query.OrderByDescending(r => r.Floor).ThenBy(r => r.Number) : query.OrderBy(r => r.Floor).ThenBy(r => r.Number);
                    break;
                case "price":
                    query = desc ? query.OrderByDescending(r => r.RoomType!.PricePerNight).ThenBy(r => r.Number) : query.OrderBy(r => r.RoomType!.PricePerNight).ThenBy(r => r.Number);
                    break;
                case "capacity":
                    query = desc ? query.OrderByDescending(r => r.RoomType!.Capacity).ThenBy(r => r.Number) : query.OrderBy(r => r.RoomType!.Capacity).ThenBy(r => r.Number);
                    break;
                default:
                    throw new BusinessRuleException("Rendezni csak number, floor, price vagy capacity szerint lehet.");
            }

            int totalCount = await query.CountAsync();

            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(r => new RoomDto
                {
                    Id = r.Id,
                    Number = r.Number,
                    Floor = r.Floor,
                    IsActive = r.IsActive,
                    RoomTypeId = r.RoomTypeId,
                    RoomTypeName = r.RoomType!.Name,
                    Capacity = r.RoomType.Capacity,
                    PricePerNight = r.RoomType.PricePerNight
                })
                .ToListAsync();

            return new PagedResult<RoomDto>
            {
                Items = items,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<List<RoomDto>> GetAvailable(DateOnly checkIn, DateOnly checkOut, int guests)
        {
            if (checkOut <= checkIn)
            {
                throw new BusinessRuleException("A távozás napjának később kell lennie, mint az érkezés napja.");
            }
            if (guests < 1)
            {
                throw new BusinessRuleException("Legalább 1 vendég kell.");
            }

            return await _context.Rooms
                .Where(r => r.IsActive && r.RoomType!.Capacity >= guests)
                .Where(r => !r.Bookings.Any(b => b.Status != BookingStatus.Cancelled
                    && b.CheckIn < checkOut
                    && b.CheckOut > checkIn))
                .OrderBy(r => r.RoomType!.PricePerNight)
                .ThenBy(r => r.Number)
                .Select(r => new RoomDto
                {
                    Id = r.Id,
                    Number = r.Number,
                    Floor = r.Floor,
                    IsActive = r.IsActive,
                    RoomTypeId = r.RoomTypeId,
                    RoomTypeName = r.RoomType!.Name,
                    Capacity = r.RoomType.Capacity,
                    PricePerNight = r.RoomType.PricePerNight
                })
                .ToListAsync();
        }

        public async Task<RoomDto> GetById(int id)
        {
            var room = await _context.Rooms
                .Where(r => r.Id == id)
                .Select(r => new RoomDto
                {
                    Id = r.Id,
                    Number = r.Number,
                    Floor = r.Floor,
                    IsActive = r.IsActive,
                    RoomTypeId = r.RoomTypeId,
                    RoomTypeName = r.RoomType!.Name,
                    Capacity = r.RoomType.Capacity,
                    PricePerNight = r.RoomType.PricePerNight
                })
                .FirstOrDefaultAsync();

            if (room == null)
            {
                throw new NotFoundException($"Nincs {id} azonosítójú szoba.");
            }
            return room;
        }

        public async Task<RoomDto> Create(RoomSaveDto dto)
        {
            await CheckRoomTypeExists(dto.RoomTypeId);
            await CheckNumberIsFree(dto.Number, 0);

            var room = new Room
            {
                Number = dto.Number,
                Floor = dto.Floor,
                RoomTypeId = dto.RoomTypeId,
                IsActive = dto.IsActive
            };

            _context.Rooms.Add(room);
            await _context.SaveChangesAsync();
            return await GetById(room.Id);
        }

        public async Task<RoomDto> Update(int id, RoomSaveDto dto)
        {
            var room = await FindRoom(id);
            await CheckRoomTypeExists(dto.RoomTypeId);
            await CheckNumberIsFree(dto.Number, id);

            room.Number = dto.Number;
            room.Floor = dto.Floor;
            room.RoomTypeId = dto.RoomTypeId;
            room.IsActive = dto.IsActive;

            await _context.SaveChangesAsync();
            return await GetById(id);
        }

        public async Task Delete(int id)
        {
            var room = await FindRoom(id);

            bool hasBookings = await _context.Bookings.AnyAsync(b => b.RoomId == id);
            if (hasBookings)
            {
                throw new ConflictException("A szoba nem törölhető, mert van hozzá foglalás. Állítsa inaktívra helyette.");
            }

            _context.Rooms.Remove(room);
            await _context.SaveChangesAsync();
        }

        private async Task<Room> FindRoom(int id)
        {
            var room = await _context.Rooms.FindAsync(id);
            if (room == null)
            {
                throw new NotFoundException($"Nincs {id} azonosítójú szoba.");
            }
            return room;
        }

        private async Task CheckRoomTypeExists(int roomTypeId)
        {
            bool exists = await _context.RoomTypes.AnyAsync(t => t.Id == roomTypeId);
            if (!exists)
            {
                throw new BusinessRuleException($"Nincs {roomTypeId} azonosítójú szobatípus.");
            }
        }

        private async Task CheckNumberIsFree(string number, int ownId)
        {
            bool taken = await _context.Rooms.AnyAsync(r => r.Number == number && r.Id != ownId);
            if (taken)
            {
                throw new ConflictException($"Már van {number} számú szoba.");
            }
        }

        private static void CheckPaging(int page, int pageSize)
        {
            if (page < 1)
            {
                throw new BusinessRuleException("Az oldalszám legalább 1 legyen.");
            }
            if (pageSize < 1 || pageSize > 50)
            {
                throw new BusinessRuleException("Az oldalméret 1 és 50 között lehet.");
            }
        }
    }
}
