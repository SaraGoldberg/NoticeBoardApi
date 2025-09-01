using System.ComponentModel.DataAnnotations;

namespace NoticeBoardApi.Models.DTOs
{
    public class NoticeResponseDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string? Author { get; set; } = string.Empty;
        public string? AuthorUrl { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public bool? IsActive { get; set; }
        public int? Priority { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string? Category { get; set; }
        public string? ImageUrl { get; set; }
        public LocationDto? Location { get; set; }
        public bool? IsExpired => ExpiryDate.HasValue && ExpiryDate.Value < DateTime.UtcNow;
        public double? DistanceFromUser { get; set; } // מרחק מהמשתמש (בק"מ)
    }
}
