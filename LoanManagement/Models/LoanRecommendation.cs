using System.ComponentModel.DataAnnotations;

namespace LoanManagement.Models
{
    public class LoanRecommendation
    {
        [Key]
        public int RecommendationId { get; set; }

        [Required]
        public int ApplicationId { get; set; }

        [Required]
        public int LoanOfficerId { get; set; }

        [Required]
        public decimal RecommendedLoanAmount { get; set; }

        [Required]
        public decimal RecommendedInterestRate { get; set; }

        [Required]
        public int RecommendedTenure { get; set; }

        public string? OfficerRemarks { get; set; }

        public string RecommendationStatus { get; set; } = "Pending";

        public DateTime RecommendationDate { get; set; } = DateTime.Now;

        // Approval fields
        public decimal? ApprovedLoanAmount { get; set; }

        public decimal? ApprovedInterestRate { get; set; }

        public int? ApprovedTenure { get; set; }

        public int? ManagerId { get; set; }

        public string? ApprovalRemarks { get; set; }

        public DateTime? ApprovalDate { get; set; }
    }
}
