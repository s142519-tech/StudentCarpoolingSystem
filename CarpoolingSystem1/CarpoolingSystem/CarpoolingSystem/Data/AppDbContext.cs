using CarpoolingSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace CarpoolingSystem.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users => Set<User>();
        public DbSet<Ride> Rides => Set<Ride>();
        public DbSet<RideRequest> RideRequests => Set<RideRequest>();

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    }
}
