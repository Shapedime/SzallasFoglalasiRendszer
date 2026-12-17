using Microsoft.AspNetCore.Mvc;
using SzallasFoglalas.Api.Dtos;
using SzallasFoglalas.Api.Services;

namespace SzallasFoglalas.Api.Controllers
{
    [ApiController]
    [Route("api/reports")]
    public class ReportsController : ControllerBase
    {
        private readonly ReportService _reportService;

        public ReportsController(ReportService reportService)
        {
            _reportService = reportService;
        }

        [HttpGet("occupancy")]
        public async Task<ActionResult<List<RoomTypeOccupancyDto>>> GetOccupancy(DateOnly from, DateOnly to)
        {
            return Ok(await _reportService.GetOccupancyByRoomType(from, to));
        }

        [HttpGet("room-ratings")]
        public async Task<ActionResult<List<RoomRatingDto>>> GetRoomRatings()
        {
            return Ok(await _reportService.GetAverageRatingByRoom());
        }

        [HttpGet("revenue")]
        public async Task<ActionResult<RevenueDto>> GetRevenue(DateOnly from, DateOnly to)
        {
            return Ok(await _reportService.GetRevenue(from, to));
        }

        [HttpGet("top-guests")]
        public async Task<ActionResult<List<TopGuestDto>>> GetTopGuests(int limit = 5)
        {
            return Ok(await _reportService.GetTopGuests(limit));
        }
    }
}
