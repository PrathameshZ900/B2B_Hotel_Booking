using Hotel_Booking_B2B_Server.Models;
using Microsoft.EntityFrameworkCore;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Agent> Agents { get; set; }
    public DbSet<HotelBooking> HotelBookings { get; set; }
    public DbSet<AuditLog> AuditLogs { get; set; }
}