using System;
using System.ComponentModel.DataAnnotations;

namespace LoanManagement.Models
{
    public class LoanDocument
    {

        [Key]
        public int DocumentId { get; set; }

        [Required]
        public int ApplicationId { get; set; }

        [Required]
        public int CustomerId { get; set; }

        [Required]
        public string DocumentType { get; set; }

        [Required]
        public string FileName { get; set; }

        [Required]
        public string FilePath { get; set; }

        public string Status { get; set; } = "Pending";

        public string? Remarks { get; set; }

        public DateTime UploadedDate { get; set; } = DateTime.Now;
    }
}
