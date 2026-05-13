using BarberEase.Models;
using Microsoft.EntityFrameworkCore;

namespace BarberEase.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Customer> Customers { get; set; }

        public DbSet<Appointment> Appointments { get; set; }

        public DbSet<Barber> Barbers { get; set; }

        public DbSet<Service> Services { get; set; }

        public DbSet<Payment> Payments { get; set; }

        public DbSet<AuditLog> AuditLogs { get; set; }

        public DbSet<Notification> Notifications { get; set; }
    }
}