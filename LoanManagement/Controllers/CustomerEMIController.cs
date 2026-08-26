using LoanManagement.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;

namespace LoanManagement.Controllers
{
    public class CustomerEMIController : Controller
    {
        string cs = "Data Source=DESKTOP-48DB0K2\\SQLEXPRESS;Initial Catalog=Loan;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

        private int GetCurrentCustomerId(int userId)
        {
            int customerId = userId;
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();
                    string query = "SELECT CustomerId FROM Customers WHERE UserId = @UserId";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@UserId", userId);
                        object res = cmd.ExecuteScalar();
                        if (res != null && res != DBNull.Value)
                        {
                            customerId = Convert.ToInt32(res);
                        }
                    }
                }
            }
            catch { }
            return customerId;
        }

        public IActionResult Index()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int customerId = GetCurrentCustomerId(userId.Value);
            List<EMISchedule> list = new List<EMISchedule>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
                    SELECT
                        EMIId,
                        ApplicationId,
                        CustomerId,
                        EMINumber,
                        DueDate,
                        EMIAmount,
                        PrincipalAmount,
                        InterestAmount,
                        PaidAmount,
                        RemainingAmount,
                        PaymentDate,
                        Status,
                        Remarks
                    FROM EMISchedules
                    WHERE CustomerId = @CustomerId 
                       OR CustomerId = @UserId
                       OR ApplicationId IN (SELECT ApplicationId FROM LoanApplications WHERE CustomerId = @CustomerId OR CustomerId = @UserId)
                    ORDER BY DueDate";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerId", customerId);
                cmd.Parameters.AddWithValue("@UserId", userId.Value);

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(MapEMI(dr));
                    }
                }
            }

            return View(list);
        }

        public IActionResult Details(int id)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int customerId = GetCurrentCustomerId(userId.Value);
            EMISchedule emi = null;

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
                    SELECT *
                    FROM EMISchedules
                    WHERE EMIId = @EMIId
                    AND (CustomerId = @CustomerId OR CustomerId = @UserId OR ApplicationId IN (SELECT ApplicationId FROM LoanApplications WHERE CustomerId = @CustomerId OR CustomerId = @UserId))";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@EMIId", id); 
                cmd.Parameters.AddWithValue("@CustomerId", customerId);
                cmd.Parameters.AddWithValue("@UserId", userId.Value);

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        emi = MapEMI(dr);
                    }
                }
            }

            if (emi == null)
            {
                return NotFound();
            }

            return View(emi);
        }

        public IActionResult Upcoming()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int customerId = GetCurrentCustomerId(userId.Value);
            List<EMISchedule> list = new List<EMISchedule>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
                    SELECT *
                    FROM EMISchedules
                    WHERE (CustomerId = @CustomerId OR CustomerId = @UserId OR ApplicationId IN (SELECT ApplicationId FROM LoanApplications WHERE CustomerId = @CustomerId OR CustomerId = @UserId))
                    AND Status = 'Pending'
                    AND DueDate >= CAST(GETDATE() AS DATE)
                    ORDER BY DueDate";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerId", customerId);
                cmd.Parameters.AddWithValue("@UserId", userId.Value);

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(MapEMI(dr));
                    }
                }
            }

            return View(list);
        }

        public IActionResult Pending()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int customerId = GetCurrentCustomerId(userId.Value);
            List<EMISchedule> list = GetByStatus(customerId, userId.Value, "Pending");

            return View(list);
        }

        public IActionResult Overdue()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int customerId = GetCurrentCustomerId(userId.Value);
            List<EMISchedule> list = new List<EMISchedule>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
                    SELECT *
                    FROM EMISchedules
                    WHERE (CustomerId = @CustomerId OR CustomerId = @UserId OR ApplicationId IN (SELECT ApplicationId FROM LoanApplications WHERE CustomerId = @CustomerId OR CustomerId = @UserId))
                    AND Status = 'Pending'
                    AND DueDate < CAST(GETDATE() AS DATE)
                    ORDER BY DueDate";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerId", customerId);
                cmd.Parameters.AddWithValue("@UserId", userId.Value);

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(MapEMI(dr));
                    }
                }
            }

            return View(list);
        }

        public IActionResult History()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int customerId = GetCurrentCustomerId(userId.Value);
            List<EMISchedule> list = GetByStatus(customerId, userId.Value, "Paid");

            return View(list);
        }

        private List<EMISchedule> GetByStatus(int customerId, int userId, string status)
        {
            List<EMISchedule> list = new List<EMISchedule>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
                    SELECT *
                    FROM EMISchedules
                    WHERE (CustomerId = @CustomerId OR CustomerId = @UserId OR ApplicationId IN (SELECT ApplicationId FROM LoanApplications WHERE CustomerId = @CustomerId OR CustomerId = @UserId))
                    AND Status = @Status
                    ORDER BY DueDate";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerId", customerId);
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@Status", status);

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(MapEMI(dr));
                    }
                }
            }

            return list;
        }

        private EMISchedule MapEMI(SqlDataReader dr)
        {
            return new EMISchedule
            {
                EMIId = Convert.ToInt32(dr["EMIId"]),
                ApplicationId = Convert.ToInt32(dr["ApplicationId"]),
                CustomerId = Convert.ToInt32(dr["CustomerId"]),
                EMINumber = Convert.ToInt32(dr["EMINumber"]),
                DueDate = Convert.ToDateTime(dr["DueDate"]),
                EMIAmount = Convert.ToDecimal(dr["EMIAmount"]),
                PrincipalAmount = Convert.ToDecimal(dr["PrincipalAmount"]),
                InterestAmount = Convert.ToDecimal(dr["InterestAmount"]),
                PaidAmount = Convert.ToDecimal(dr["PaidAmount"]),
                RemainingAmount = Convert.ToDecimal(dr["RemainingAmount"]),
                PaymentDate = dr["PaymentDate"] == DBNull.Value ? null : Convert.ToDateTime(dr["PaymentDate"]),
                Status = dr["Status"] != DBNull.Value ? dr["Status"].ToString() : "Pending",
                Remarks = dr["Remarks"] == DBNull.Value ? null : dr["Remarks"].ToString()
            };
        }
    }
}