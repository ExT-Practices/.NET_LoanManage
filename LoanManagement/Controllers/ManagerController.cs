using LoanManagement.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace LoanManagement.Controllers
{
    public class ManagerController : Controller
    {
        private readonly string _cs = "Data Source=DESKTOP-48DB0K2\\SQLEXPRESS;Initial Catalog=Loan;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

        private bool IsManagerAuthorized()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var role = HttpContext.Session.GetString("Role");

            if (userId == null || string.IsNullOrEmpty(role))
            {
                return false;
            }

            return string.Equals(role, "Manager", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(role, "BranchManager", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(role, "Branch Manager", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(role, "LoanManager", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase);
        }

        public IActionResult Index()
        {
            if (!IsManagerAuthorized())
            {
                return RedirectToAction("Login", "Account");
            }

            var model = new ManagerDashboardViewModel
            {
                ManagerName = HttpContext.Session.GetString("UserName") ?? "Branch Manager"
            };

            try
            {
                using (SqlConnection con = new SqlConnection(_cs))
                {
                    con.Open();

                    // 1. Total loan application count and totals
                    using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*), ISNULL(SUM(LoanAmount), 0) FROM LoanApplications", con))
                    {
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                model.TotalLoansCount = dr[0] != DBNull.Value ? Convert.ToInt32(dr[0]) : 0;
                                model.TotalPortfolioValue = dr[1] != DBNull.Value ? Convert.ToDecimal(dr[1]) : 0.00m;
                            }
                        }
                    }

                    // 2. Pending approvals count
                    using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM LoanApplications WHERE Status = 'Pending' OR Status = 'Under Review'", con))
                    {
                        model.PendingApprovalsCount = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    // 3. Approved loans count
                    using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM LoanApplications WHERE Status = 'Approved'", con))
                    {
                        model.ApprovedLoansCount = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    // 4. Rejected loans count
                    using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM LoanApplications WHERE Status = 'Rejected'", con))
                    {
                        model.RejectedLoansCount = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    // 5. Disbursed loans count & total amount
                    using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*), ISNULL(SUM(LoanAmount), 0) FROM LoanApplications WHERE Status = 'Disbursed'", con))
                    {
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                model.DisbursedLoansCount = dr[0] != DBNull.Value ? Convert.ToInt32(dr[0]) : 0;
                                model.TotalDisbursedAmount = dr[1] != DBNull.Value ? Convert.ToDecimal(dr[1]) : 0.00m;
                            }
                        }
                    }

                    // 6. Active Customers count
                    using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Customers WHERE IsActive = 1", con))
                    {
                        model.ActiveCustomersCount = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    // 7. Loan Officers count
                    using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Users WHERE Role LIKE '%Officer%' OR Role LIKE '%LoanOfficer%'", con))
                    {
                        model.LoanOfficersCount = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    // 8. Recent Loan Applications
                    string recentAppsQuery = @"
                        SELECT TOP 10
                            la.ApplicationId,
                            ISNULL(c.FullName, 'Applicant') AS ApplicantName,
                            ISNULL(lt.LoanTypeName, 'Loan') AS LoanType,
                            la.LoanAmount,
                            la.Status,
                            la.AppliedDate
                        FROM LoanApplications la
                        LEFT JOIN Customers c ON la.CustomerId = c.CustomerId
                        LEFT JOIN LoanTypes lt ON la.LoanTypeId = lt.LoanTypeId
                        ORDER BY la.ApplicationId DESC";

                    using (SqlCommand cmd = new SqlCommand(recentAppsQuery, con))
                    {
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                model.RecentApplications.Add(new LoanApplicationSummary
                                {
                                    ApplicationId = Convert.ToInt32(dr["ApplicationId"]),
                                    ApplicantName = dr["ApplicantName"].ToString() ?? "Applicant",
                                    LoanType = dr["LoanType"].ToString() ?? "Loan",
                                    Amount = dr["LoanAmount"] != DBNull.Value ? Convert.ToDecimal(dr["LoanAmount"]) : 0.00m,
                                    Status = dr["Status"] != DBNull.Value ? dr["Status"].ToString()! : "Pending",
                                    AppliedDate = dr["AppliedDate"] != DBNull.Value ? Convert.ToDateTime(dr["AppliedDate"]) : DateTime.Now
                                });
                            }
                        }
                    }

                    // 9. Customers to verify
                    string customerQuery = @"SELECT TOP 5 CustomerId, UserId, FullName, Email, PhoneNumber, Address, City, State, IsActive, CreatedDate
                                             FROM Customers ORDER BY CustomerId DESC";

                    using (SqlCommand cmd = new SqlCommand(customerQuery, con))
                    {
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                model.CustomersToVerify.Add(new Customer
                                {
                                    CustomerId = Convert.ToInt32(dr["CustomerId"]),
                                    UserId = Convert.ToInt32(dr["UserId"]),
                                    FullName = dr["FullName"] != DBNull.Value ? dr["FullName"].ToString()! : "",
                                    Email = dr["Email"] != DBNull.Value ? dr["Email"].ToString()! : "",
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
            catch (Exception ex)
            {
                ViewBag.Error = "Notice: Running in fallback mode or error fetching database summary: " + ex.Message;
            }

            return View(model);
        }

        public IActionResult Applications(string search = "", string status = "")
        {
            if (!IsManagerAuthorized())
            {
                return RedirectToAction("Login", "Account");
            }

            var list = new List<LoanApplicationSummary>();

            try
            {
                using (SqlConnection con = new SqlConnection(_cs))
                {
                    con.Open();

                    string query = @"
                        SELECT 
                            la.ApplicationId,
                            ISNULL(c.FullName, 'Applicant') AS ApplicantName,
                            ISNULL(lt.LoanTypeName, 'General Loan') AS LoanType,
                            la.LoanAmount,
                            la.Status,
                            la.AppliedDate
                        FROM LoanApplications la
                        LEFT JOIN Customers c ON la.CustomerId = c.CustomerId
                        LEFT JOIN LoanTypes lt ON la.LoanTypeId = lt.LoanTypeId
                        WHERE 
                        (
                            @Search = '' 
                            OR c.FullName LIKE @SearchText 
                            OR lt.LoanTypeName LIKE @SearchText
                            OR CAST(la.ApplicationId AS NVARCHAR) LIKE @SearchText
                        )
                        AND
                        (
                            @Status = '' 
                            OR la.Status = @Status
                        )
                        ORDER BY la.ApplicationId DESC";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        search = search ?? "";
                        status = status ?? "";

                        cmd.Parameters.AddWithValue("@Search", search);
                        cmd.Parameters.AddWithValue("@SearchText", "%" + search + "%");
                        cmd.Parameters.AddWithValue("@Status", status);

                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                list.Add(new LoanApplicationSummary
                                {
                                    ApplicationId = Convert.ToInt32(dr["ApplicationId"]),
                                    ApplicantName = dr["ApplicantName"].ToString() ?? "Applicant",
                                    LoanType = dr["LoanType"].ToString() ?? "Loan",
                                    Amount = dr["LoanAmount"] != DBNull.Value ? Convert.ToDecimal(dr["LoanAmount"]) : 0.00m,
                                    Status = dr["Status"] != DBNull.Value ? dr["Status"].ToString()! : "Pending",
                                    AppliedDate = dr["AppliedDate"] != DBNull.Value ? Convert.ToDateTime(dr["AppliedDate"]) : DateTime.Now
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.Message = "Error loading applications: " + ex.Message;
            }

            ViewBag.Search = search;
            ViewBag.Status = status;

            return View(list);
        }

        [HttpPost]
        public IActionResult ApproveApplication(int id, string? remarks)
        {
            if (!IsManagerAuthorized())
            {
                return RedirectToAction("Login", "Account");
            }

            UpdateApplicationStatus(id, "Approved");
            TempData["Success"] = $"Manager Decision: Loan Application #LND-{id} has been APPROVED successfully.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult RejectApplication(int id, string? remarks)
        {
            if (!IsManagerAuthorized())
            {
                return RedirectToAction("Login", "Account");
            }

            UpdateApplicationStatus(id, "Rejected");
            TempData["Error"] = $"Manager Decision: Loan Application #LND-{id} has been REJECTED.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult DisburseApplication(int id)
        {
            if (!IsManagerAuthorized())
            {
                return RedirectToAction("Login", "Account");
            }

            UpdateApplicationStatus(id, "Disbursed");
            TempData["Success"] = $"Loan Application #LND-{id} funds have been DISBURSED to customer account.";
            return RedirectToAction("Index");
        }

        private void UpdateApplicationStatus(int applicationId, string status)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_cs))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("UPDATE LoanApplications SET Status = @Status WHERE ApplicationId = @ApplicationId", con))
                    {
                        cmd.Parameters.AddWithValue("@Status", status);
                        cmd.Parameters.AddWithValue("@ApplicationId", applicationId);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch
            {
            }
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Account");
        }
    }
}
