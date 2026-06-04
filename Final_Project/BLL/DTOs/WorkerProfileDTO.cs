using System.ComponentModel.DataAnnotations;

namespace BLL.DTOs
{
    public class WorkerProfileDTO
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public int CategoryId { get; set; }

        [StringLength(500, ErrorMessage = "Bio cannot exceed 500 characters")]
        public string? Bio { get; set; }

        [Range(1, 10000, ErrorMessage = "Hourly rate must be between 1 and 10000")]
        public decimal? HourlyRate { get; set; }

        [StringLength(200, ErrorMessage = "Skills cannot exceed 200 characters")]
        public string? Skills { get; set; }

        [StringLength(200, ErrorMessage = "Experience cannot exceed 200 characters")]
        public string? Experience { get; set; }

        public string? UserName { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public decimal TotalEarnings { get; set; }
        public double AverageRating { get; set; }
        public int ReviewCount { get; set; }
        public string? CategoryName { get; set; }
    }
}
