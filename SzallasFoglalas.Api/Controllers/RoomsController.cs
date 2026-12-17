using Microsoft.AspNetCore.Mvc;
using SzallasFoglalas.Api.Dtos;
using SzallasFoglalas.Api.Services;

namespace SzallasFoglalas.Api.Controllers
{
    [ApiController]
    [Route("api/rooms")]
    public class RoomsController : ControllerBase
    {
        private readonly RoomService _roomService;

        public RoomsController(RoomService roomService)
        {
            _roomService = roomService;
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<RoomDto>>> GetAll(
            int? roomTypeId,
            bool? isActive,
            string? sortBy,
            bool desc = false,
            int page = 1,
            int pageSize = 10)
        {
            return Ok(await _roomService.GetAll(roomTypeId, isActive, sortBy, desc, page, pageSize));
        }

        [HttpGet("available")]
        public async Task<ActionResult<List<RoomDto>>> GetAvailable(DateOnly checkIn, DateOnly checkOut, int guests = 1)
        {
            return Ok(await _roomService.GetAvailable(checkIn, checkOut, guests));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<RoomDto>> GetById(int id)
        {
            return Ok(await _roomService.GetById(id));
        }

        [HttpPost]
        public async Task<ActionResult<RoomDto>> Create(RoomSaveDto dto)
        {
            var created = await _roomService.Create(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<RoomDto>> Update(int id, RoomSaveDto dto)
        {
            return Ok(await _roomService.Update(id, dto));
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _roomService.Delete(id);
            return NoContent();
        }
    }
}
