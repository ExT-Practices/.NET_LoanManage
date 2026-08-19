using System;
using System.ComponentModel.DataAnnotations;

namespace LoanManagement.Models
{
    public class LoanApplication
    {
        [Key]
        public int ApplicationId { get; set; }

        [Required]
        public int CustomerId { get; set; }

        [Required]
        public int LoanTypeId { get; set; }

        [Required]
        public decimal LoanAmount { get; set; }

        [Required]
        public int Tenure { get; set; }

        [Required]
        public decimal InterestRate { get; set; }

        public string? Purpose { get; set; }

        public string Status { get; set; } = "Pending";

        public DateTime AppliedDate { get; set; } = DateTime.Now;
    }
}
