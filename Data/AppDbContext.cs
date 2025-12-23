using Microsoft.EntityFrameworkCore;
using SpaceTrip.Microservices.Models;

namespace SpaceTrip.Microservices.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // Utilisateurs
        public DbSet<User> Users { get; set; }

        // Ressources
        public DbSet<Hotel> Hotels { get; set; }
        public DbSet<Restaurant> Restaurants { get; set; }
        public DbSet<Activite> Activites { get; set; }
        public DbSet<Fusee> Fusees { get; set; }
        public DbSet<Destination> Destinations { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<ReservationItem> ReservationItems { get; set; }
        public DbSet<Payment> Payments { get; set; }



    }
}
