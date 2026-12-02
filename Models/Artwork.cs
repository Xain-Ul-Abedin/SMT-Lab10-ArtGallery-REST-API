using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ArtGallery_REST_API.Models
{
    public class Artwork
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string ArtistName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Medium { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [Column(TypeName = "decimal(10, 2)")]
        [Range(1, 1000000)]
        public decimal Price { get; set; }

        [Required]
        [StringLength(30)]
        public string Status { get; set; } = "AVAILABLE";

        [StringLength(260)]
        public string? ImageUrl { get; set; }
    }
}
