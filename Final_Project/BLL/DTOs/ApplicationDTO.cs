using System.ComponentModel.DataAnnotations;

namespace BLL.DTOs
{
    public class ApplicationDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Job ID is required")]
        public int JobId { get; set; }

        public int WorkerId { get; set; }

        [Required(ErrorMessage = "Bid amount is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Bid amount must be greater than 0")]
        public decimal BidAmount { get; set; }

        [StringLength(1000, ErrorMessage = "Cover letter cannot exceed 1000 characters")]
        public string? CoverLetter { get; set; }

        public int Status { get; set; } // 0: Pending, 1: Accepted, 2: Completed

        public DateTime AppliedAt { get; set; }

        public string? JobTitle { get; set; }
        public string? WorkerName { get; set; }
        public int JobStatus { get; set; }
    }
}
