using Microsoft.EntityFrameworkCore;
using BarberBookingAPI.Models;

namespace BarberBookingAPI.Data
{
    public class BarberBookingApi : DbContext
    {
        public BarberBookingApi(DbContextOptions<BarberBookingApi> options) : base(options) { }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
    }
}