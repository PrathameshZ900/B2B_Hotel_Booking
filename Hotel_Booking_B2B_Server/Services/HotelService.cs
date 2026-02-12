using Hotel_Booking_B2B_Server.DTOs;
using Hotel_Booking_B2B_Server.IServices;
using Hotel_Booking_B2B_Server.Models;
using System.Text;
using System.Security.Cryptography;
using System.Text.Json;
using Hotel_Booking_B2B_Server.Helpers;

namespace Hotel_Booking_B2B_Server.Services
{
    public class HotelService : IHotelService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;
        private readonly ApplicationDbContext _context;

        public HotelService(HttpClient httpClient, IConfiguration config, ApplicationDbContext context)
        {
            _httpClient = httpClient;
            _config = config;
            _context = context;
        }

        public async Task<object> SearchHotelsAsync(HotelSearchRequestDto request)
        {
            var apiKey = _config["HotelBeds:ApiKey"];
            var secret = _config["HotelBeds:Secret"];
            var baseUrl = _config["HotelBeds:BaseUrl"];

            var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();
            var signatureRaw = apiKey + secret + timestamp;

            using var sha256 = SHA256.Create();
            var hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(signatureRaw));
            var signature = BitConverter.ToString(hash).Replace("-", "").ToLower();
            var destinationCode = CityCodeHelper.GetDestinationCode(request.City);

            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add("Api-Key", apiKey);
            _httpClient.DefaultRequestHeaders.Add("X-Signature", signature);
            _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");

            var body = new
            {
                stay = new
                {
                    checkIn = request.CheckIn.ToString("yyyy-MM-dd"),
                    checkOut = request.CheckOut.ToString("yyyy-MM-dd")
                },
                occupancies = new[]
                {
            new
            {
                rooms = 1,
                adults = request.Guests,
                children = 0
            }
        },
                destination = new
                {
                    code = destinationCode
                }
            };

            var content = new StringContent(
                JsonSerializer.Serialize(body),
                Encoding.UTF8,
                "application/json"
            );

            var response = await _httpClient.PostAsync(
                $"{baseUrl}/hotel-api/1.0/hotels",
                content
            );

            var result = await response.Content.ReadAsStringAsync();

            return result;
        }


        public async Task<object> BookHotelAsync(HotelBookingRequestDto request, int agentId)
        {
            // 1️⃣ Create Pending Booking
            var booking = new HotelBooking
            {
                AgentID = agentId,
                HotelID = request.HotelId,
                HotelName = request.HotelName,
                City = request.City,
                CheckIn = request.CheckIn,
                CheckOut = request.CheckOut,
                Guests = request.Guests,
                TotalPrice = request.TotalPrice,
                BookingStatus = "Pending",
                CreatedOn = DateTime.UtcNow
            };

            _context.HotelBookings.Add(booking);
            await _context.SaveChangesAsync();

            try
            {
                var apiKey = _config["HotelBeds:ApiKey"];
                var secret = _config["HotelBeds:Secret"];

                var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();
                var signatureRaw = apiKey + secret + timestamp;

                using var sha256 = SHA256.Create();
                var hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(signatureRaw));
                var signature = BitConverter.ToString(hash).Replace("-", "").ToLower();

                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Add("Api-Key", apiKey);
                _httpClient.DefaultRequestHeaders.Add("X-Signature", signature);
                _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");

                // 2️⃣ Prepare Booking Body (REAL structure required by HotelBeds)
                var body = new
                {
                    holder = new
                    {
                        name = "John",
                        surname = "Doe"
                    },
                    rooms = new[]
                    {
                new
                {
                    rateKey = request.RateKey,
                    paxes = new[]
                    {
                        new
                        {
                            roomId = 1,
                            type = "AD",
                            name = "John",
                            surname = "Doe"
                        }
                    }
                }
            },
                    clientReference = $"BOOK-{booking.BookingID}"
                };

                var content = new StringContent(
                    JsonSerializer.Serialize(body),
                    Encoding.UTF8,
                    "application/json"
                );

                // 3️⃣ IMPORTANT: Use relative URL (BaseAddress already set)
                var response = await _httpClient.PostAsync(
                    "/hotel-api/1.0/bookings",
                    content
                );

                var apiResponse = await response.Content.ReadAsStringAsync();

                // 4️⃣ Update Booking Status
                booking.BookingStatus = response.IsSuccessStatusCode
                    ? "Confirmed"
                    : "Failed";

                booking.APIResponse = apiResponse;

                await _context.SaveChangesAsync();

                // 5️⃣ Insert Audit Log
                _context.AuditLogs.Add(new AuditLog
                {
                    AgentID = agentId,
                    Action = "Hotel Booking",
                    Status = booking.BookingStatus,
                    Message = response.IsSuccessStatusCode
                                ? "Booking Successful"
                                : "Booking Failed",
                    CreatedOn = DateTime.UtcNow
                });

                await _context.SaveChangesAsync();

                return booking;
            }
            catch (Exception ex)
            {
                booking.BookingStatus = "Failed";
                booking.APIResponse = ex.Message;

                await _context.SaveChangesAsync();

                return new
                {
                    message = "Booking failed",
                    error = ex.Message
                };
            }
        }

    }
}
