using LoanManagement.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Data.SqlClient;

namespace LoanManagement.Controllers
{
    public class AccountController : Controller
    {
        string cs = "Data Source=DESKTOP-48DB0K2\\SQLEXPRESS;Initial Catalog=Loan;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(User user)
        {
            if (!ModelState.IsValid)
            {
                return View(user);
            }
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Users WHERE Email = @Email", con))
                {
                    cmd.Parameters.AddWithValue("@Email", user.Email);
                    int count = (int)cmd.ExecuteScalar();
                    if (count > 0)
                    {
                        ViewBag.Message = "Email already registered.";
                        return View(user);
                    }
                }

                using (SqlCommand cmd1 = new SqlCommand(@"INSERT INTO Users
                            (FullName, Email, PasswordHash, Role, IsActive, CreatedDate)
                            VALUES
                            (@FullName, @Email, @Password, @Role, @IsActive, @CreatedDate)", con))
                {
                    cmd1.Parameters.AddWithValue("@FullName", user.FullName);
                    cmd1.Parameters.AddWithValue("@Email", user.Email);
                    cmd1.Parameters.AddWithValue("@Password", user.Password ?? (object)DBNull.Value);
                    cmd1.Parameters.AddWithValue("@Role", string.IsNullOrEmpty(user.Role) ? "Customer" : user.Role);
                    cmd1.Parameters.AddWithValue("@IsActive", true);
                    cmd1.Parameters.AddWithValue("@CreatedDate", DateTime.Now);

                    cmd1.ExecuteNonQuery();
                    TempData["Success"] = "Registration successful. Please Login.";
                }
                return RedirectToAction("Login");
            }
        }

        public IActionResult Login()
        {
            var role = HttpContext.Session.GetString("Role");
            if (!string.IsNullOrEmpty(role))
            {
                if (string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase))
                {
                    return RedirectToAction("Index", "Admin");
                }
                else if (string.Equals(role, "LoanOfficer", StringComparison.OrdinalIgnoreCase) ||
                         string.Equals(role, "Loan Officer", StringComparison.OrdinalIgnoreCase) ||
                         string.Equals(role, "Officer", StringComparison.OrdinalIgnoreCase))
                {
                    return RedirectToAction("Index", "LoanOfficer");
                }
            }
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                using (SqlCommand cmd = new SqlCommand(@"
            SELECT UserId, FullName, Role
            FROM Users
            WHERE Email = @Email
            AND PasswordHash = @Password
            AND IsActive = 1", con))
                {
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@Password", password);

                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            string role = dr["Role"] != DBNull.Value ? dr["Role"].ToString() : "";

                            HttpContext.Session.SetInt32(
                                "UserId",
                                Convert.ToInt32(dr["UserId"])
                            );

                            HttpContext.Session.SetString(
                                "UserName",
                                dr["FullName"].ToString()
                            );

                            HttpContext.Session.SetString(
                                "Role",
                                role
                            );

                            if (string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase))
                            {
                                return RedirectToAction("Index", "Admin");
                            }
                            else if (string.Equals(role, "LoanOfficer", StringComparison.OrdinalIgnoreCase) ||
                                     string.Equals(role, "Loan Officer", StringComparison.OrdinalIgnoreCase) ||
                                     string.Equals(role, "Officer", StringComparison.OrdinalIgnoreCase))
                            {
                                return RedirectToAction("Index", "LoanOfficer");
                            }
                            else
                            {
                                return RedirectToAction("Index", "CustomerLoan");
                            }
                        }
                    }
                }
            }

            ViewBag.Message = "Invalid Email or Password";

            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
