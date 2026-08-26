using System.ComponentModel.DataAnnotations;

namespace LoanManagement.Models
{
    public class LoanPayment
    {
        [Key]
        public int PaymentId { get; set; }

        [Required]
        public int EMIId { get; set; }

        [Required]
        public int ApplicationId { get; set; }

        [Required]
        public int CustomerId { get; set; }

        [Required] 
        public string CustomerName { get; set; }

        [Required]
        public decimal PaymentAmount { get; set; }

        [Required]
        public DateTime PaymentDate { get; set; }

        [Required]
        public string PaymentMode { get; set; } = "UPI";

        public string? TransactionReference { get; set; }

        [Required]
        public string PaymentStatus { get; set; } = "Success";

        public int? CollectedBy { get; set; }

        public string? Remarks { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}
