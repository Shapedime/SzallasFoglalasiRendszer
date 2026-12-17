using Microsoft.AspNetCore.Mvc;
using SzallasFoglalas.Api.Dtos;
using SzallasFoglalas.Api.Services;

namespace SzallasFoglalas.Api.Controllers
{
    [ApiController]
    [Route("api/roomtypes")]
    public class RoomTypesController : ControllerBase
    {
        private readonly RoomTypeService _roomTypeService;

        public RoomTypesController(RoomTypeService roomTypeService)
        {
            _roomTypeService = roomTypeService;
        }

        [HttpGet]
        public async Task<ActionResult<List<RoomTypeDto>>> GetAll()
        {
            return Ok(await _roomTypeService.GetAll());
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<RoomTypeDto>> GetById(int id)
        {
            return Ok(await _roomTypeService.GetById(id));
        }

        [HttpPost]
        public async Task<ActionResult<RoomTypeDto>> Create(RoomTypeSaveDto dto)
        {
            var created = await _roomTypeService.Create(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<RoomTypeDto>> Update(int id, RoomTypeSaveDto dto)
        {
            return Ok(await _roomTypeService.Update(id, dto));
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _roomTypeService.Delete(id);
            return NoContent();
        }
    }
}
