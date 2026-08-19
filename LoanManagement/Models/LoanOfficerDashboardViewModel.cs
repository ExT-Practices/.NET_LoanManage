using System;
using System.Collections.Generic;

namespace LoanManagement.Models
{
    public class LoanOfficerDashboardViewModel
    {
        public string OfficerName { get; set; } = "Loan Officer";
        public int TotalAssignedApplications { get; set; }
        public int PendingReviewCount { get; set; }
        public int ApprovedTodayCount { get; set; }
        public int RejectedCount { get; set; }
        public int CustomersToVerifyCount { get; set; }

        public List<LoanApplicationSummary> PendingApplications { get; set; } = new List<LoanApplicationSummary>();
        public List<Customer> CustomersToVerify { get; set; } = new List<Customer>();
    }
}
