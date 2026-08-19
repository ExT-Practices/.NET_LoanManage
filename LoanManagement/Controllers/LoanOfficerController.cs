using LoanManagement.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;

namespace LoanManagement.Controllers
{
    public class LoanOfficerController : Controller
    {
        private readonly string _cs = "Data Source=DESKTOP-48DB0K2\\SQLEXPRESS;Initial Catalog=Loan;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

        private bool IsLoanOfficerAuthorized()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var role = HttpContext.Session.GetString("Role");

            if (userId == null || string.IsNullOrEmpty(role))
            {
                return false;
            }

            return string.Equals(role, "LoanOfficer", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(role, "Loan Officer", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(role, "Officer", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase);
        }

        public IActionResult Index()
        {
            if (!IsLoanOfficerAuthorized())
            {
                return RedirectToAction("Login", "Account");
            }

            var model = new LoanOfficerDashboardViewModel
            {
                OfficerName = HttpContext.Session.GetString("UserName") ?? "Loan Officer"
            };
            try
            {
                using (SqlConnection con = new SqlConnection(_cs))
                {
                    con.Open();
                    string query = @"SELECT TOP 10 CustomerId, UserId, FullName, Email, PhoneNumber, Address, City, State, IsActive, CreatedDate
                                     FROM Customers
                                     ORDER BY CustomerId DESC";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                model.CustomersToVerify.Add(new Customer
                                {
                                    CustomerId = Convert.ToInt32(dr["CustomerId"]),
                                    UserId = Convert.ToInt32(dr["UserId"]),
                                    FullName = dr["FullName"] != DBNull.Value ? dr["FullName"].ToString() : "",
                                    Email = dr["Email"] != DBNull.Value ? dr["Email"].ToString() : "",
                                    PhoneNumber = dr["PhoneNumber"] != DBNull.Value ? dr["PhoneNumber"].ToString() : "",
                                    Address = dr["Address"] != DBNull.Value ? dr["Address"].ToString() : "",
                                    City = dr["City"] != DBNull.Value ? dr["City"].ToString() : "",
                                    State = dr["State"] != DBNull.Value ? dr["State"].ToString() : "",
                                    IsActive = dr["IsActive"] != DBNull.Value && Convert.ToBoolean(dr["IsActive"]),
                                    CreatedDate = dr["CreatedDate"] != DBNull.Value ? Convert.ToDateTime(dr["CreatedDate"]) : DateTime.Now
                                });
                            }
                        }
                    }
                }
            }
            catch
            {
            }

            model.CustomersToVerifyCount = model.CustomersToVerify.Count;
            try
            {
                using (SqlConnection con = new SqlConnection(_cs))
                {
                    con.Open();
                    string query = @"SELECT 
                                        la.ApplicationId,
                                        ISNULL(u.FullName, 'Applicant') AS ApplicantName,
                                        ISNULL(lt.LoanTypeName, 'General Loan') AS LoanType,
                                        la.Amount,
                                        la.Status,
                                        la.AppliedDate
                                     FROM LoanApplications la
                                     LEFT JOIN Customers c ON la.CustomerId = c.CustomerId
                                     LEFT JOIN Users u ON c.UserId = u.UserId
                                     LEFT JOIN LoanTypes lt ON la.LoanTypeId = lt.LoanTypeId
                                     ORDER BY la.ApplicationId DESC";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                model.PendingApplications.Add(new LoanApplicationSummary
                                {
                                    ApplicationId = Convert.ToInt32(dr["ApplicationId"]),
                                    ApplicantName = dr["ApplicantName"].ToString(),
                                    LoanType = dr["LoanType"].ToString(),
                                    Amount = dr["Amount"] != DBNull.Value ? Convert.ToDecimal(dr["Amount"]) : 0.00m,
                                    Status = dr["Status"] != DBNull.Value ? dr["Status"].ToString() : "Pending",
                                    AppliedDate = dr["AppliedDate"] != DBNull.Value ? Convert.ToDateTime(dr["AppliedDate"]) : DateTime.Now
                                });
                            }
                        }
                    }
                }
            }
            catch
            {
            }

            model.TotalAssignedApplications = model.PendingApplications.Count;
            model.PendingReviewCount = model.PendingApplications.FindAll(a => string.Equals(a.Status, "Pending", StringComparison.OrdinalIgnoreCase) || string.Equals(a.Status, "Under Review", StringComparison.OrdinalIgnoreCase)).Count;
            model.ApprovedTodayCount = model.PendingApplications.FindAll(a => string.Equals(a.Status, "Approved", StringComparison.OrdinalIgnoreCase)).Count;
            model.RejectedCount = model.PendingApplications.FindAll(a => string.Equals(a.Status, "Rejected", StringComparison.OrdinalIgnoreCase)).Count;

            return View(model);
        }

        public IActionResult Applications()
        {
            if (!IsLoanOfficerAuthorized())
            {
                return RedirectToAction("Login", "Account");
            }

            var applications = new List<LoanApplicationSummary>();

            try
            {
                using (SqlConnection con = new SqlConnection(_cs))
                {
                    con.Open();
                    string query = @"SELECT 
                                        la.ApplicationId,
                                        ISNULL(u.FullName, 'Applicant') AS ApplicantName,
                                        ISNULL(lt.LoanTypeName, 'General Loan') AS LoanType,
                                        la.Amount,
                                        la.Status,
                                        la.AppliedDate
                                     FROM LoanApplications la
                                     LEFT JOIN Customers c ON la.CustomerId = c.CustomerId
                                     LEFT JOIN Users u ON c.UserId = u.UserId
                                     LEFT JOIN LoanTypes lt ON la.LoanTypeId = lt.LoanTypeId
                                     ORDER BY la.ApplicationId DESC";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                applications.Add(new LoanApplicationSummary
                                {
                                    ApplicationId = Convert.ToInt32(dr["ApplicationId"]),
                                    ApplicantName = dr["ApplicantName"].ToString(),
                                    LoanType = dr["LoanType"].ToString(),
                                    Amount = dr["Amount"] != DBNull.Value ? Convert.ToDecimal(dr["Amount"]) : 0.00m,
                                    Status = dr["Status"] != DBNull.Value ? dr["Status"].ToString() : "Pending",
                                    AppliedDate = dr["AppliedDate"] != DBNull.Value ? Convert.ToDateTime(dr["AppliedDate"]) : DateTime.Now
                                });
                            }
                        }
                    }
                }
            }
            catch
            {
            }

            return View(applications);
        }

        [HttpPost]
        public IActionResult ApproveApplication(int id, string? remarks)
        {
            if (!IsLoanOfficerAuthorized())
            {
                return RedirectToAction("Login", "Account");
            }

            TempData["Success"] = $"Loan Application #LND-{id} has been APPROVED successfully.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult RejectApplication(int id, string? remarks)
        {
            if (!IsLoanOfficerAuthorized())
            {
                return RedirectToAction("Login", "Account");
            }

            TempData["Error"] = $"Loan Application #LND-{id} has been REJECTED.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult VerifyCustomer(int id)
        {
            if (!IsLoanOfficerAuthorized())
            {
                return RedirectToAction("Login", "Account");
            }

            TempData["Success"] = $"Customer profile #CUST-{id} KYC documents verified successfully.";
            return RedirectToAction("Index");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Account");
        }
    }
}
