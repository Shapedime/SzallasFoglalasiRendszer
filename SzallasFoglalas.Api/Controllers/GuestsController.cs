using Microsoft.AspNetCore.Mvc;
using SzallasFoglalas.Api.Dtos;
using SzallasFoglalas.Api.Services;

namespace SzallasFoglalas.Api.Controllers
{
    [ApiController]
    [Route("api/guests")]
    public class GuestsController : ControllerBase
    {
        private readonly GuestService _guestService;

        public GuestsController(GuestService guestService)
        {
            _guestService = guestService;
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<GuestDto>>> GetAll(
            string? sortBy,
            bool desc = false,
            int page = 1,
            int pageSize = 10)
        {
            return Ok(await _guestService.GetAll(sortBy, desc, page, pageSize));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<GuestDto>> GetById(int id)
        {
            return Ok(await _guestService.GetById(id));
        }

        [HttpPost]
        public async Task<ActionResult<GuestDto>> Create(GuestSaveDto dto)
        {
            var created = await _guestService.Create(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<GuestDto>> Update(int id, GuestSaveDto dto)
        {
            return Ok(await _guestService.Update(id, dto));
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _guestService.Delete(id);
            return NoContent();
        }
    }
}
