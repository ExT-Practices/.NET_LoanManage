using System.ComponentModel.DataAnnotations;

namespace LoanManagement.Models
{
    public class EMISchedule
    {
        [Key]
        public int EMIId { get; set; }

        [Required]
        public int ApplicationId { get; set; }

        [Required]
        public int CustomerId { get; set; }

        [Required]
        public int EMINumber { get; set; }

        [Required]
        public DateTime DueDate { get; set; }

        [Required]
        public decimal EMIAmount { get; set; }

        [Required]
        public decimal PrincipalAmount { get; set; }

        [Required]
        public decimal InterestAmount { get; set; }

        public decimal PaidAmount { get; set; }

        public decimal RemainingAmount { get; set; }

        public DateTime? PaymentDate { get; set; }

        public string Status { get; set; } 

        public string? Remarks { get; set; }
    }

    public class GenerateEMIViewModel
    {
        public int ApplicationId { get; set; }

        public int CustomerId { get; set; }

        public decimal LoanAmount { get; set; }

        public decimal InterestRate { get; set; }

        public int Tenure { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime FirstDueDate { get; set; }
    }
}
