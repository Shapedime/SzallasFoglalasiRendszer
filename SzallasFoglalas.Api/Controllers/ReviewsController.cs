using Microsoft.AspNetCore.Mvc;
using SzallasFoglalas.Api.Dtos;
using SzallasFoglalas.Api.Services;

namespace SzallasFoglalas.Api.Controllers
{
    [ApiController]
    [Route("api/reviews")]
    public class ReviewsController : ControllerBase
    {
        private readonly ReviewService _reviewService;

        public ReviewsController(ReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<ReviewDto>>> GetAll(
            int? roomId,
            string? sortBy,
            bool desc = false,
            int page = 1,
            int pageSize = 10)
        {
            return Ok(await _reviewService.GetAll(roomId, sortBy, desc, page, pageSize));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ReviewDto>> GetById(int id)
        {
            return Ok(await _reviewService.GetById(id));
        }

        [HttpPost]
        public async Task<ActionResult<ReviewDto>> Create(ReviewSaveDto dto)
        {
            var created = await _reviewService.Create(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
    }
}
