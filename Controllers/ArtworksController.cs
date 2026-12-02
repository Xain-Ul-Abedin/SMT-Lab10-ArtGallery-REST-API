using ArtGallery_REST_API.Data;
using ArtGallery_REST_API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ArtGallery_REST_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ArtworksController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public ArtworksController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // GET: api/artworks
        [HttpGet]
        public async Task<IActionResult> GetArtworks()
        {
            var artworks = await _context.Artworks
                .OrderByDescending(a => a.Id)
                .ToListAsync();
            return Ok(artworks);
        }

        // GET: api/artworks/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetArtwork(int id)
        {
            var artwork = await _context.Artworks.FindAsync(id);
            if (artwork == null)
                return NotFound(new { message = "Artwork not found" });

            return Ok(artwork);
        }

        // POST: api/artworks
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CreateArtwork([FromForm] Artwork artwork, IFormFile? photo)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (photo != null && photo.Length > 0)
            {
                string? err = ValidateImage(photo);
                if (err != null) return BadRequest(err);
                artwork.ImageUrl = await SaveImageAsync(photo);
            }

            _context.Artworks.Add(artwork);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetArtwork), new { id = artwork.Id }, artwork);
        }

        // PUT: api/artworks/5
        [HttpPut("{id}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdateArtwork(int id, [FromForm] Artwork updated, IFormFile? photo)
        {
            var existing = await _context.Artworks.FindAsync(id);
            if (existing == null)
                return NotFound(new { message = "Artwork not found" });

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (photo != null && photo.Length > 0)
            {
                string? err = ValidateImage(photo);
                if (err != null) return BadRequest(err);
                DeleteImage(existing.ImageUrl);
                existing.ImageUrl = await SaveImageAsync(photo);
            }

            existing.Title = updated.Title;
            existing.ArtistName = updated.ArtistName;
            existing.Medium = updated.Medium;
            existing.Description = updated.Description;
            existing.Price = updated.Price;
            existing.Status = updated.Status;

            await _context.SaveChangesAsync();
            return Ok(existing);
        }

        // DELETE: api/artworks/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteArtwork(int id)
        {
            var artwork = await _context.Artworks.FindAsync(id);
            if (artwork == null)
                return NotFound(new { message = "Artwork not found" });

            DeleteImage(artwork.ImageUrl);
            _context.Artworks.Remove(artwork);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Artwork deleted successfully" });
        }

        private static string? ValidateImage(IFormFile file)
        {
            string[] allowed = { ".jpg", ".jpeg", ".png", ".webp" };
            string ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowed.Contains(ext))
                return "Only JPG, JPEG, PNG, and WEBP images are allowed.";
            if (file.Length > 5 * 1024 * 1024)
                return "Maximum image size is 5 MB.";
            return null;
        }

        private async Task<string> SaveImageAsync(IFormFile file)
        {
            string folder = Path.Combine(_env.WebRootPath ?? Path.Combine(_env.ContentRootPath, "wwwroot"), "uploads");
            Directory.CreateDirectory(folder);
            string fileName = $"{Guid.NewGuid():N}{Path.GetExtension(file.FileName).ToLowerInvariant()}";
            string fullPath = Path.Combine(folder, fileName);
            await using var stream = new FileStream(fullPath, FileMode.Create);
            await file.CopyToAsync(stream);
            return $"/uploads/{fileName}";
        }

        private void DeleteImage(string? imageUrl)
        {
            if (string.IsNullOrWhiteSpace(imageUrl))
                return;
            string filePath = Path.Combine(_env.WebRootPath ?? Path.Combine(_env.ContentRootPath, "wwwroot"), "uploads", Path.GetFileName(imageUrl));
            if (System.IO.File.Exists(filePath))
                System.IO.File.Delete(filePath);
        }
    }
}
