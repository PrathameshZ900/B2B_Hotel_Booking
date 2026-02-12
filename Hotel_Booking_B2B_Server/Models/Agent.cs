using System.ComponentModel.DataAnnotations;

namespace Hotel_Booking_B2B_Server.Models
{
    public class Agent
    {
        [Key]
        public int AgentID { get; set; }
        public string CompanyName { get; set; }
        public string ContactPerson { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string PasswordHash { get; set; }
        public string ApiKey { get; set; }
        public string Role { get; set; } = "Agent";
        public DateTime RegisteredOn { get; set; }
    }
}
