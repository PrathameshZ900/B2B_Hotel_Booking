using Hotel_Booking_B2B_Server.DTOs;
using Hotel_Booking_B2B_Server.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Hotel_Booking_B2B_Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly JwtService _jwtService;

        public AuthController(ApplicationDbContext context, JwtService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.Email) || string.IsNullOrEmpty(dto.Password))
                return BadRequest("Email and Password are required.");

            var agent = await _context.Agents
                .FirstOrDefaultAsync(a => a.Email == dto.Email);

            if (agent == null)
                return Unauthorized("Invalid credentials");

            bool isValidPassword = BCrypt.Net.BCrypt.Verify(dto.Password, agent.PasswordHash);

            if (!isValidPassword)
                return Unauthorized("Invalid credentials");

            var token = _jwtService.GenerateToken(
                agent.AgentID,
                agent.Email,
                agent.Role
            );

            return Ok(new
            {
                Message = "Login successful",
                Token = token
            });
        }
    }
}