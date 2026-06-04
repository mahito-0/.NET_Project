using System;
using System.ComponentModel.DataAnnotations;

namespace BLL.DTOs
{
    public class PaymentDTO
    {
        public int Id { get; set; }

        public int ApplicationId { get; set; }

        public int JobId { get; set; }

        [Required(ErrorMessage = "Amount is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
        public decimal Amount { get; set; }

        public DateTime PaymentDate { get; set; }

        [StringLength(50, ErrorMessage = "Payment method cannot exceed 50 characters")]
        public string? PaymentMethod { get; set; }

        [StringLength(100, ErrorMessage = "Transaction ID cannot exceed 100 characters")]
        public string? TransactionId { get; set; }
    }
}
