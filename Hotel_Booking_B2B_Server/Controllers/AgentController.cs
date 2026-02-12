using Hotel_Booking_B2B_Server.DTOs;
using Hotel_Booking_B2B_Server.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Hotel_Booking_B2B_Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AgentController : ControllerBase
    {
        private readonly IAgentService _agentService;

        public AgentController(IAgentService agentService)
        {
            _agentService = agentService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterAgentDto dto)
        {
            var result = await _agentService.Register(dto);
            return Ok(result);
        }

        [Authorize]
        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var agentId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)
            );

            var result = await _agentService.GetProfileAsync(agentId);
            return Ok(result);
        }
    }
}