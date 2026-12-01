using Microsoft.EntityFrameworkCore;
using ArtPortfolio.Models;

namespace ArtPortfolio.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Artwork>().HasData(
            new Artwork { Id = 1, Title = "Tucker Portrait", ImagePath = "/images/artworks/dp_tucker.jpg", CreatedAt = new DateTime(2026, 11, 1, 0, 0, 0, DateTimeKind.Utc), Medium = "Digital Painting", Year = 2026, Description = "Our family dog Tucker, an Irishdoodle", IsFeatured = true},
            new Artwork { Id = 2, Title = "Cicada Stipple", ImagePath = "/images/artworks/s_cicada.jpg", CreatedAt = new DateTime(2026, 10, 15, 0, 0, 0, DateTimeKind.Utc), Medium = "Pen and Ink", Year = 2022, Description = "Stipple drawing of a cicada", IsFeatured = false},
            new Artwork { Id = 3, Title = "Ojiro from MHA", ImagePath = "/images/artworks/s_ojiro.png", CreatedAt = new DateTime(2026, 9, 10, 0, 0, 0, DateTimeKind.Utc), Medium = "Digital Sketch", Year = 2022, Description = "Ojiro from My Hero Academia", IsFeatured = false}
            //add one per image, sep by commas
            
        );
    }

    public DbSet<Artwork> Artworks { get; set; }
}