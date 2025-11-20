using Microsoft.EntityFrameworkCore;
using KooliProjekt.Models;  // Make sure this is the namespace where your models are located

namespace KooliProjekt.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        { }

        // Define DbSets for each model (i.e., tables)
        public DbSet<Cinema> Cinemas { get; set; }
        public DbSet<Showtime> Showtimes { get; set; }
        public DbSet<Movie> Movies { get; set; }
        public DbSet<Ostapiletid> Ostapiletid { get; set; }
        public DbSet<Seat> Seats { get; set; }
    }
}
