using ArtGallery_REST_API.Models;
using Microsoft.EntityFrameworkCore;

namespace ArtGallery_REST_API.Data
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(AppDbContext context, IWebHostEnvironment env, ILogger logger)
        {
            string uploads = Path.Combine(env.WebRootPath ?? Path.Combine(env.ContentRootPath, "wwwroot"), "uploads");
            Directory.CreateDirectory(uploads);

            await context.Database.EnsureCreatedAsync();

            if (!await context.Artworks.AnyAsync())
            {
                var seed = new List<Artwork>
                {
                    new()
                    {
                        Title = "Midnight Calligraphic Reverie",
                        ArtistName = "Sadequain Naqvi",
                        Medium = "Oil on Canvas",
                        Description = "Modernist calligraphic brushwork on deep cobalt ground.",
                        Price = 850.00m,
                        Status = "AVAILABLE",
                        ImageUrl = "/uploads/midnight_reverie.png"
                    },
                    new()
                    {
                        Title = "Monsoon Horizon",
                        ArtistName = "Zainab Vance",
                        Medium = "Acrylic",
                        Description = "Layered azure sky washes over coastal silhouettes.",
                        Price = 420.00m,
                        Status = "AVAILABLE",
                        ImageUrl = "/uploads/monsoon_horizon.png"
                    },
                    new()
                    {
                        Title = "Indus Twilight",
                        ArtistName = "Anna Molka",
                        Medium = "Oil on Canvas",
                        Description = "Warm impasto sunset reflection across river plains.",
                        Price = 610.00m,
                        Status = "RESERVED",
                        ImageUrl = "/uploads/indus_twilight.png"
                    },
                    new()
                    {
                        Title = "Walled City Heritage",
                        ArtistName = "A.R. Chughtai",
                        Medium = "Watercolor",
                        Description = "Architectural study inspired by historic Lahore arches.",
                        Price = 340.00m,
                        Status = "SOLD",
                        ImageUrl = "/uploads/walled_city.png"
                    }
                };

                await context.Artworks.AddRangeAsync(seed);
                await context.SaveChangesAsync();
                logger.LogInformation("Seeded {Count} initial artworks into Lab10ArtGalleryDB.", seed.Count);
            }
        }
    }
}
