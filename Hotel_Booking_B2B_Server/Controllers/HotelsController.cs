using Hotel_Booking_B2B_Server.DTOs;
using Hotel_Booking_B2B_Server.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Hotel_Booking_B2B_Server.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class HotelsController : ControllerBase
    {
        private readonly IHotelService _hotelService;

        public HotelsController(IHotelService hotelService)
        {
            _hotelService = hotelService;
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] HotelSearchRequestDto request)
        {
            var result = await _hotelService.SearchHotelsAsync(request);
            return Ok(result);
        }

        [Authorize]
        [HttpPost("book")]
        public async Task<IActionResult> Book([FromBody] HotelBookingRequestDto request)
        {
            var agentId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var result = await _hotelService.BookHotelAsync(request, agentId);

            return Ok(result);
        }
    }


}
