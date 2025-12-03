using CinemaAppMVC.Models;
using Microsoft.EntityFrameworkCore;

namespace CinemaAppMVC
{
    public class CinemaContext : DbContext
    {
        public CinemaContext(DbContextOptions<CinemaContext> options) : base(options)
        {
        }

        public DbSet<Movie> Movies { get; set; }
        public DbSet<Session> Sessions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Session>()
                .HasOne(s => s.Movie)
                .WithMany(m => m.Sessions)
                .HasForeignKey(s => s.MovieId)
                .OnDelete(DeleteBehavior.Cascade); 
            
            modelBuilder.Entity<Movie>().HasData(
                new Movie
                {
                    Id = 1,
                    Title = "Inception",
                    Genre = "Sci-Fi",
                    Description = "A thief who steals corporate secrets through the use of dream-sharing technology.",
                    DurationMinutes = 148
                },
                new Movie
                {
                    Id = 2,
                    Title = "The Grand Budapest Hotel",
                    Genre = "Comedy",
                    Description = "A writer encounters the owner of an aging high-class hotel.",
                    DurationMinutes = 99
                }
            );

            modelBuilder.Entity<Session>().HasData(
                new Session
                {
                    Id = 1,
                    MovieId = 1, 
                    RoomNumber = 1,
                    StartTime = DateTime.Parse("2025-11-26 18:00:00"),
                    TicketPrice = 12.50
                },
                new Session
                {
                    Id = 2,
                    MovieId = 1, 
                    RoomNumber = 1,
                    StartTime = DateTime.Parse("2025-11-26 21:00:00"),
                    TicketPrice = 14.00
                },
                new Session
                {
                    Id = 3,
                    MovieId = 2, 
                    RoomNumber = 2,
                    StartTime = DateTime.Parse("2025-11-26 19:30:00"),
                    TicketPrice = 10.00
                }
            );
        }
    }
}
