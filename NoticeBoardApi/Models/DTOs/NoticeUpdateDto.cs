using System.ComponentModel.DataAnnotations;

namespace NoticeBoardApi.Models.DTOs
{
    public class NoticeUpdateDto
    {
        [StringLength(200)]
        public string? Title { get; set; }

        [StringLength(2000)]
        public string? Content { get; set; }

        [Range(1, 5)]
        public int? Priority { get; set; }

        public DateTime? ExpiryDate { get; set; }

        [StringLength(50)]
        public string? Category { get; set; }

        [StringLength(500)]
        public string? ImageUrl { get; set; }

        public bool? IsActive { get; set; }

        public LocationDto? Location { get; set; }
    }
}
