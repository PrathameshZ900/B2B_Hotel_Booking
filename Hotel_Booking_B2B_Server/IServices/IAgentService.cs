using Hotel_Booking_B2B_Server.DTOs;

namespace Hotel_Booking_B2B_Server.IServices
{
    public interface IAgentService
    {
        Task<object> Register(RegisterAgentDto dto);
        Task<object> GetProfileAsync(int agentId);
    }
}
