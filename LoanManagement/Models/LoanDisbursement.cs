using System.ComponentModel.DataAnnotations;

namespace LoanManagement.Models
{
    public class LoanDisbursement
    {

        [Key]
        public int DisbursementId { get; set; }

        [Required]
        public int ApplicationId { get; set; }

        [Required]
        public int CustomerId { get; set; }

        [Required]
        public decimal ApprovedLoanAmount { get; set; }

        [Required]
        public decimal DisbursementAmount { get; set; }

        public DateTime DisbursementDate { get; set; }

        [Required]
        public string DisbursementMode { get; set; }

        public string? AccountNumber { get; set; }

        public string? TransactionReference { get; set; }

        public string Status { get; set; } = "Pending";

        public string? Remarks { get; set; }
    }
}
