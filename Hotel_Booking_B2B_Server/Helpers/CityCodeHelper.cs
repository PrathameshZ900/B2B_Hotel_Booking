namespace Hotel_Booking_B2B_Server.Helpers
{
    public static class CityCodeHelper
    {
        private static readonly Dictionary<string, string> CityCodes = new()
    {
        { "mumbai", "BOM" },
        { "delhi", "DEL" },
        { "bangalore", "BLR" },
        { "chennai", "MAA" },
        { "kolkata", "CCU" },
        { "hyderabad", "HYD" },
        { "pune", "PNQ" },
        { "ahmedabad", "AMD" }
    };

        public static string GetDestinationCode(string city)
        {
            if (CityCodes.TryGetValue(city.ToLower(), out var code))
                return code;

            return "DEL"; 
        }
    }
}
