using Microsoft.EntityFrameworkCore;
using SzallasFoglalas.Api.Data;
using SzallasFoglalas.Api.Dtos;
using SzallasFoglalas.Api.Exceptions;
using SzallasFoglalas.Api.Models;

namespace SzallasFoglalas.Api.Services
{
    public class RoomTypeService
    {
        private readonly AppDbContext _context;

        public RoomTypeService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<RoomTypeDto>> GetAll()
        {
            return await _context.RoomTypes
                .OrderBy(t => t.Name)
                .Select(t => ToDto(t))
                .ToListAsync();
        }

        public async Task<RoomTypeDto> GetById(int id)
        {
            var roomType = await FindRoomType(id);
            return ToDto(roomType);
        }

        public async Task<RoomTypeDto> Create(RoomTypeSaveDto dto)
        {
            await CheckNameIsFree(dto.Name, 0);

            var roomType = new RoomType
            {
                Name = dto.Name,
                Capacity = dto.Capacity,
                PricePerNight = dto.PricePerNight,
                Description = dto.Description
            };

            _context.RoomTypes.Add(roomType);
            await _context.SaveChangesAsync();
            return ToDto(roomType);
        }

        public async Task<RoomTypeDto> Update(int id, RoomTypeSaveDto dto)
        {
            var roomType = await FindRoomType(id);
            await CheckNameIsFree(dto.Name, id);

            roomType.Name = dto.Name;
            roomType.Capacity = dto.Capacity;
            roomType.PricePerNight = dto.PricePerNight;
            roomType.Description = dto.Description;

            await _context.SaveChangesAsync();
            return ToDto(roomType);
        }

        public async Task Delete(int id)
        {
            var roomType = await FindRoomType(id);

            bool hasRooms = await _context.Rooms.AnyAsync(r => r.RoomTypeId == id);
            if (hasRooms)
            {
                throw new ConflictException("A szobatípus nem törölhető, mert tartozik hozzá szoba.");
            }

            _context.RoomTypes.Remove(roomType);
            await _context.SaveChangesAsync();
        }

        private async Task<RoomType> FindRoomType(int id)
        {
            var roomType = await _context.RoomTypes.FindAsync(id);
            if (roomType == null)
            {
                throw new NotFoundException($"Nincs {id} azonosítójú szobatípus.");
            }
            return roomType;
        }

        private async Task CheckNameIsFree(string name, int ownId)
        {
            bool taken = await _context.RoomTypes.AnyAsync(t => t.Name == name && t.Id != ownId);
            if (taken)
            {
                throw new ConflictException($"Már van '{name}' nevű szobatípus.");
            }
        }

        private static RoomTypeDto ToDto(RoomType roomType)
        {
            return new RoomTypeDto
            {
                Id = roomType.Id,
                Name = roomType.Name,
                Capacity = roomType.Capacity,
                PricePerNight = roomType.PricePerNight,
                Description = roomType.Description
            };
        }
    }
}
