using LoanManagement.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Data.SqlClient;

namespace LoanManagement.Controllers
{
    public class AdminController : Controller
    {
        private readonly string _cs = "Data Source=DESKTOP-48DB0K2\\SQLEXPRESS;Initial Catalog=Loan;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

        private bool IsAdminAuthorized()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var role = HttpContext.Session.GetString("Role");

            return userId != null && !string.IsNullOrEmpty(role) && string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase);
        }

        public IActionResult Index()
        {
            if (!IsAdminAuthorized())
            {
                return RedirectToAction("Login", "Account");
            }

            var model = new AdminDashboardViewModel();

            try
            {
                using (SqlConnection con = new SqlConnection(_cs))
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Users", con))
                    {
                        model.TotalUsers = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Users WHERE Role = 'Customer' AND IsActive = 1", con))
                    {
                        model.ActiveCustomers = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    using (SqlCommand cmd = new SqlCommand("SELECT TOP 10 UserId, FullName, Email, Role, IsActive, CreatedDate FROM Users ORDER BY CreatedDate DESC", con))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                model.RecentUsers.Add(new User
                                {
                                    UserId = Convert.ToInt32(reader["UserId"]),
                                    FullName = reader["FullName"] != DBNull.Value ? reader["FullName"].ToString() : "",
                                    Email = reader["Email"] != DBNull.Value ? reader["Email"].ToString() : "",
                                    Role = reader["Role"] != DBNull.Value ? reader["Role"].ToString() : "",
                                    IsActive = reader["IsActive"] != DBNull.Value && Convert.ToBoolean(reader["IsActive"]),
                                    CreatedDate = reader["CreatedDate"] != DBNull.Value ? Convert.ToDateTime(reader["CreatedDate"]) : DateTime.Now
                                });
                            }
                        }
                    }
                }
            }
            catch
            {
            }

            model.TotalLoanApplications = 0;
            model.PendingApprovals = 0;
            model.TotalDisbursedAmount = 0.00m;
            model.RecentLoanApplications = new List<LoanApplicationSummary>();

            return View(model);
        }

        public IActionResult Users()
        {
            if (!IsAdminAuthorized())
            {
                return RedirectToAction("Login", "Account");
            }

            var usersList = new List<User>();

            try
            {
                using (SqlConnection con = new SqlConnection(_cs))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT UserId, FullName, Email, Role, IsActive, CreatedDate FROM Users ORDER BY CreatedDate DESC", con))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                usersList.Add(new User
                                {
                                    UserId = Convert.ToInt32(reader["UserId"]),
                                    FullName = reader["FullName"] != DBNull.Value ? reader["FullName"].ToString() : "",
                                    Email = reader["Email"] != DBNull.Value ? reader["Email"].ToString() : "",
                                    Role = reader["Role"] != DBNull.Value ? reader["Role"].ToString() : "",
                                    IsActive = reader["IsActive"] != DBNull.Value && Convert.ToBoolean(reader["IsActive"]),
                                    CreatedDate = reader["CreatedDate"] != DBNull.Value ? Convert.ToDateTime(reader["CreatedDate"]) : DateTime.Now
                                });
                            }
                        }
                    }
                }
            }
            catch
            {
            }

            return View(usersList);
        }

        [HttpPost]
        public IActionResult ToggleUserStatus(int id)
        {
            if (!IsAdminAuthorized())
            {
                return RedirectToAction("Login", "Account");
            }

            try
            {
                using (SqlConnection con = new SqlConnection(_cs))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("UPDATE Users SET IsActive = CASE WHEN IsActive = 1 THEN 0 ELSE 1 END WHERE UserId = @UserId", con))
                    {
                        cmd.Parameters.AddWithValue("@UserId", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                TempData["Success"] = "User status updated successfully.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Unable to update user status: " + ex.Message;
            }

            return RedirectToAction("Users");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Account");
        }
    }
}

