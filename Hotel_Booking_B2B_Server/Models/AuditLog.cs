using System.ComponentModel.DataAnnotations;

namespace Hotel_Booking_B2B_Server.Models
{
    public class AuditLog
    {
        [Key]
        public int LogID { get; set; }
        public int? AgentID { get; set; }
        public string Action { get; set; }
        public string Status { get; set; }
        public string Message { get; set; }
        public DateTime CreatedOn { get; set; }
    }
}
