using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using KooliProjekt.Models; // Ensure you have this to access your models like Ostapiletid and Seat

namespace KooliProjekt.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        // Constructor that passes options to the base class (IdentityDbContext)
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        { }

        // Existing DbSet properties
        public DbSet<Cinema> Cinemas { get; set; }
        public DbSet<Showtime> Showtimes { get; set; }
        public DbSet<Movie> Movies { get; set; }

        // New DbSet properties for Ostapiletid and Seat models
        public DbSet<Ostapiletid> Ostapiletid { get; set; }
        public DbSet<Seat> Seats { get; set; }
    }
}
