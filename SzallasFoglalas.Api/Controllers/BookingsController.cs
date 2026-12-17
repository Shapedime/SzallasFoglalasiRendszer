using Microsoft.AspNetCore.Mvc;
using SzallasFoglalas.Api.Dtos;
using SzallasFoglalas.Api.Models;
using SzallasFoglalas.Api.Services;

namespace SzallasFoglalas.Api.Controllers
{
    [ApiController]
    [Route("api/bookings")]
    public class BookingsController : ControllerBase
    {
        private readonly BookingService _bookingService;

        public BookingsController(BookingService bookingService)
        {
            _bookingService = bookingService;
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<BookingDto>>> GetAll(
            DateOnly? from,
            DateOnly? to,
            BookingStatus? status,
            int? guestId,
            int page = 1,
            int pageSize = 10)
        {
            return Ok(await _bookingService.GetAll(from, to, status, guestId, page, pageSize));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<BookingDto>> GetById(int id)
        {
            return Ok(await _bookingService.GetById(id));
        }

        [HttpPost]
        public async Task<ActionResult<BookingDto>> Create(BookingSaveDto dto)
        {
            var created = await _bookingService.Create(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<BookingDto>> Update(int id, BookingSaveDto dto)
        {
            return Ok(await _bookingService.Update(id, dto));
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _bookingService.Delete(id);
            return NoContent();
        }
    }
}
