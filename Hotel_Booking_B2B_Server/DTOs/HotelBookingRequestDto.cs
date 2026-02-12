namespace Hotel_Booking_B2B_Server.DTOs
{
    public class HotelBookingRequestDto
    {
        public string HotelId { get; set; }
        public string HotelName { get; set; }
        public string City { get; set; }
        public DateTime CheckIn { get; set; }
        public DateTime CheckOut { get; set; }
        public int Guests { get; set; }
        public decimal TotalPrice { get; set; }
        public string RateKey { get; set; }
    }
}
