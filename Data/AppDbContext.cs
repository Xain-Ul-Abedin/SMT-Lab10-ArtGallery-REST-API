using ArtGallery_REST_API.Models;
using Microsoft.EntityFrameworkCore;

namespace ArtGallery_REST_API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Artwork> Artworks { get; set; } = null!;
    }
}
