using System.ComponentModel.DataAnnotations;

namespace LoanManagement.Models
{
    public class LoanConfiguration
    {
        [Key]
        public int ConfigurationId { get; set; }

        [Required]
        public int LoanTypeId { get; set; }

        [Required]
        public decimal InterestRate { get; set; }

        [Required]
        public int MinTenure { get; set; }

        [Required]
        public int MaxTenure { get; set; }

        public decimal? ProcessingFee { get; set; }

        public decimal? LatePaymentCharge { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}
