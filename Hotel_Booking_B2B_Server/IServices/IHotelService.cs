using Hotel_Booking_B2B_Server.DTOs;

namespace Hotel_Booking_B2B_Server.IServices
{
    public interface IHotelService
    {
        Task<object> SearchHotelsAsync(HotelSearchRequestDto request);
        Task<object> BookHotelAsync(HotelBookingRequestDto request, int agentId);
    }
}
