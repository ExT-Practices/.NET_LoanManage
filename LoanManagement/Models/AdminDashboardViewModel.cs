using System;
using System.Collections.Generic;

namespace LoanManagement.Models
{
    public class AdminDashboardViewModel
    {
        public int TotalUsers { get; set; }
        public int ActiveCustomers { get; set; }
        public int TotalLoanApplications { get; set; }
        public int PendingApprovals { get; set; }
        public decimal TotalDisbursedAmount { get; set; }

        public List<User> RecentUsers { get; set; } = new List<User>();
        public List<LoanApplicationSummary> RecentLoanApplications { get; set; } = new List<LoanApplicationSummary>();
    }

    public class LoanApplicationSummary
    {
        public int ApplicationId { get; set; }
        public string ApplicantName { get; set; }
        public string LoanType { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; } // Pending, Approved, Rejected
        public DateTime AppliedDate { get; set; }
    }
}
