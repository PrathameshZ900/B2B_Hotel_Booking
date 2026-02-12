namespace Hotel_Booking_B2B_Server.DTOs
{
    public class HotelSearchRequestDto
    {
        public string City { get; set; }
        public DateTime CheckIn { get; set; }
        public DateTime CheckOut { get; set; }
        public int Guests { get; set; }

    }
}
