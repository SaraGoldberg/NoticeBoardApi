using System.ComponentModel.DataAnnotations;

namespace NoticeBoardApi.Models.DTOs
{
    public class NoticeCreateDto
    {
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(2000)]
        public string Content { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Author { get; set; } = string.Empty;

        [StringLength(500)]
        public string? AuthorUrl { get; set; }
        [Range(1, 5)]
        public int? Priority { get; set; } = 1;

        public DateTime? ExpiryDate { get; set; }

        [StringLength(50)]
        public string Category { get; set; }

        [StringLength(500)]
        public string? ImageUrl { get; set; }

        public LocationDto? Location { get; set; }
    }

    public class LocationDto
    {
        [Required]
        public double Latitude { get; set; }

        [Required]
        public double Longitude { get; set; }

        [Required]
        public string Address { get; set; } = string.Empty;

        public string? City { get; set; }
        public string? Country { get; set; }
    }
}