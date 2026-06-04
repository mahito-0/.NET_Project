using System;
using System.ComponentModel.DataAnnotations;

namespace BLL.DTOs
{
    public class ReviewDTO
    {
        public int Id { get; set; }

        public int JobId { get; set; }

        public int ReviewerId { get; set; }

        public int RevieweeId { get; set; }

        [Required(ErrorMessage = "Rating is required")]
        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5")]
        public int Rating { get; set; }

        [StringLength(1000, ErrorMessage = "Comment cannot exceed 1000 characters")]
        public string? Comment { get; set; }

        public DateTime CreatedAt { get; set; }
        
        public string? ReviewerName { get; set; }
        public string? JobTitle { get; set; }
    }
}
