using System.ComponentModel.DataAnnotations;

namespace LoanManagement.Models
{
    public class LoanType
    {
        [Key]
        public int LoanTypeId { get; set; }

        [Required]
        public string LoanTypeName { get; set; }

        [Required]
        public decimal InterestRate { get; set; }

        [Required]
        public decimal MinAmount { get; set; }

        [Required]
        public decimal MaxAmount { get; set; }

        [Required]
        public int MaxTenure { get; set; }

        [Required]
        public int MinTenure { get; set; }

        public decimal? ProcessingFee { get; set; }

        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}
