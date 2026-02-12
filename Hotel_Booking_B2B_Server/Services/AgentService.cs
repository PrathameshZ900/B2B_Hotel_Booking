using Hotel_Booking_B2B_Server.DTOs;
using Hotel_Booking_B2B_Server.IServices;
using Hotel_Booking_B2B_Server.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;

namespace Hotel_Booking_B2B_Server.Services
{
    public class AgentService : IAgentService
    {
        private readonly ApplicationDbContext _context;

        public AgentService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<object> Register(RegisterAgentDto dto)
        {
            if (await _context.Agents.AnyAsync(a => a.Email == dto.Email))
                throw new Exception("Email already registered.");

            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(dto.Password);
            string apiKey = GenerateApiKey();

            var agent = new Agent
            {
                CompanyName = dto.CompanyName,
                ContactPerson = dto.ContactPerson,
                Email = dto.Email,
                Phone = dto.Phone,
                PasswordHash = hashedPassword,
                ApiKey = apiKey,
                Role = "Agent",
                RegisteredOn = DateTime.UtcNow
            };

            await _context.Agents.AddAsync(agent);
            await _context.SaveChangesAsync();

            var log = new AuditLog
            {
                AgentID = agent.AgentID,
                Action = "Agent Registration",
                Status = "Success",
                Message = $"Agent {agent.Email} registered successfully.",
                CreatedOn = DateTime.UtcNow
            };

            await _context.AuditLogs.AddAsync(log);
            await _context.SaveChangesAsync();

            return new
            {
                Message = "Agent registered successfully",
                ApiKey = apiKey
            };
        }

        public async Task<object> GetProfileAsync(int agentId)
        {
            var agent = await _context.Agents
                .Where(a => a.AgentID == agentId)
                .Select(a => new
                {
                    a.AgentID,
                    a.CompanyName,
                    a.ContactPerson,
                    a.Email,
                    a.Phone,
                    a.ApiKey,
                    a.Role,
                    a.RegisteredOn
                })
                .FirstOrDefaultAsync();

            if (agent == null)
                throw new Exception("Agent not found");

            return agent;
        }

        private string GenerateApiKey()
        {
            var randomBytes = RandomNumberGenerator.GetBytes(32);
            return Convert.ToBase64String(randomBytes);
        }
    }
}