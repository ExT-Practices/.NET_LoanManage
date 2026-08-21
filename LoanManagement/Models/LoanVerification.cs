using System.ComponentModel.DataAnnotations;

namespace LoanManagement.Models
{
    public class LoanVerification
    {
        [Key]
        public int VerificationId { get; set; }

        [Required]
        public int ApplicationId { get; set; }

        [Required]
        public int CustomerId { get; set; }

        public int? VerifiedBy { get; set; }

        public bool CustomerVerified { get; set; }

        public bool DocumentVerified { get; set; }

        public bool IncomeVerified { get; set; }

        public bool EmploymentVerified { get; set; }

        public bool BankDetailsVerified { get; set; }

        public string Status { get; set; } = "Pending";

        public string? Remarks { get; set; }

        public DateTime? VerificationDate { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}
