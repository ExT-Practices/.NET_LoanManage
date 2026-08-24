using System;
using System.Collections.Generic;

namespace LoanManagement.Models
{
    public class ManagerDashboardViewModel
    {
        public string ManagerName { get; set; } = "Manager";
        public int TotalLoansCount { get; set; }
        public decimal TotalPortfolioValue { get; set; }
        public int PendingApprovalsCount { get; set; }
        public int ApprovedLoansCount { get; set; }
        public int RejectedLoansCount { get; set; }
        public int DisbursedLoansCount { get; set; }
        public decimal TotalDisbursedAmount { get; set; }
        public int ActiveCustomersCount { get; set; }
        public int LoanOfficersCount { get; set; }

        public List<LoanApplicationSummary> RecentApplications { get; set; } = new List<LoanApplicationSummary>();
        public List<Customer> CustomersToVerify { get; set; } = new List<Customer>();
    }
}
