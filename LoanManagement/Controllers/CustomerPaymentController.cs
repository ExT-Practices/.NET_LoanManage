using LoanManagement.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;

namespace LoanManagement.Controllers
{
    public class CustomerPaymentController : Controller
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
                    SELECT * FROM EMISchedules 
                    WHERE (CustomerId = @CustomerId 
                           OR CustomerId = @UserId 
                           OR ApplicationId IN (SELECT ApplicationId FROM LoanApplications WHERE CustomerId = @CustomerId OR CustomerId = @UserId))
                      AND Status IN ('Pending', 'Partially Paid') 
                    ORDER BY DueDate";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerId", customerId);
                cmd.Parameters.AddWithValue("@UserId", userId.Value);

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new EMISchedule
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
                            Status = dr["Status"]?.ToString() ?? "Pending"
                        });
                    }
                }
            }

            return View(list);
        }

        [HttpGet]
        public IActionResult MakePayment(int id)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            EMISchedule? emi = GetCustomerEMI(id, userId.Value);

            if (emi == null)
            {
                return NotFound();
            }

            if (emi.Status == "Paid")
            {
                TempData["Error"] = "This EMI is already paid.";
                return RedirectToAction("Index");
            }

            ViewBag.EMIId = emi.EMIId;
            ViewBag.ApplicationId = emi.ApplicationId;
            ViewBag.CustomerId = emi.CustomerId;
            ViewBag.EMINumber = emi.EMINumber;
            ViewBag.EMIAmount = emi.EMIAmount;
            ViewBag.RemainingAmount = emi.RemainingAmount;
            ViewBag.DueDate = emi.DueDate;

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SubmitPayment(int emiId, decimal paymentAmount, string paymentMode, string? transactionReference, string? remarks)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            EMISchedule? emi = GetCustomerEMI(emiId, userId.Value);

            if (emi == null)
            {
                return NotFound();
            }

            if (paymentAmount <= 0)
            {
                TempData["Error"] = "Payment amount must be greater than 0.";
                return RedirectToAction("MakePayment", new { id = emiId });
            }

            if (paymentAmount > emi.RemainingAmount)
            {
                TempData["Error"] = "Payment amount cannot exceed remaining EMI amount.";
                return RedirectToAction("MakePayment", new { id = emiId });
            }

            string paymentStatus = "Pending";

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
                    INSERT INTO LoanPayments
                    (
                        EMIId,
                        ApplicationId,
                        CustomerId,
                        PaymentAmount,
                        PaymentDate,
                        PaymentMode,
                        TransactionReference,
                        PaymentStatus,
                        Remarks
                    )
                    VALUES
                    (
                        @EMIId,
                        @ApplicationId,
                        @CustomerId,
                        @PaymentAmount,
                        GETDATE(),
                        @PaymentMode,
                        @TransactionReference,
                        @PaymentStatus,
                        @Remarks
                    )";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@EMIId", emi.EMIId);
                cmd.Parameters.AddWithValue("@ApplicationId", emi.ApplicationId);
                cmd.Parameters.AddWithValue("@CustomerId", emi.CustomerId);
                cmd.Parameters.AddWithValue("@PaymentAmount", paymentAmount);
                cmd.Parameters.AddWithValue("@PaymentMode", paymentMode);
                cmd.Parameters.AddWithValue("@TransactionReference", (object?)transactionReference ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PaymentStatus", paymentStatus);
                cmd.Parameters.AddWithValue("@Remarks", (object?)remarks ?? DBNull.Value);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            TempData["Success"] = "Payment submitted successfully. Waiting for verification.";
            return RedirectToAction("PaymentHistory");
        }

        public IActionResult PaymentHistory()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int customerId = GetCurrentCustomerId(userId.Value);
            List<LoanPayment> list = new List<LoanPayment>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
                    SELECT * FROM LoanPayments 
                    WHERE CustomerId = @CustomerId 
                       OR CustomerId = @UserId 
                       OR ApplicationId IN (SELECT ApplicationId FROM LoanApplications WHERE CustomerId = @CustomerId OR CustomerId = @UserId)
                    ORDER BY CreatedDate DESC";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerId", customerId);
                cmd.Parameters.AddWithValue("@UserId", userId.Value);

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(MapPayment(dr));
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
            LoanPayment? payment = null;

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
                    SELECT * FROM LoanPayments 
                    WHERE PaymentId = @PaymentId 
                      AND (CustomerId = @CustomerId 
                           OR CustomerId = @UserId 
                           OR ApplicationId IN (SELECT ApplicationId FROM LoanApplications WHERE CustomerId = @CustomerId OR CustomerId = @UserId))";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@PaymentId", id);
                cmd.Parameters.AddWithValue("@CustomerId", customerId);
                cmd.Parameters.AddWithValue("@UserId", userId.Value);

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        payment = MapPayment(dr);
                    }
                }
            }

            if (payment == null)
            {
                return NotFound();
            }

            return View(payment);
        }

        private EMISchedule? GetCustomerEMI(int emiId, int userId)
        {
            int customerId = GetCurrentCustomerId(userId);
            EMISchedule? emi = null;

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
                    SELECT * FROM EMISchedules 
                    WHERE EMIId = @EMIId 
                      AND (CustomerId = @CustomerId 
                           OR CustomerId = @UserId 
                           OR ApplicationId IN (SELECT ApplicationId FROM LoanApplications WHERE CustomerId = @CustomerId OR CustomerId = @UserId))";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@EMIId", emiId);
                cmd.Parameters.AddWithValue("@CustomerId", customerId);
                cmd.Parameters.AddWithValue("@UserId", userId);

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        emi = new EMISchedule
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
                            Status = dr["Status"]?.ToString() ?? "Pending"
                        };
                    }
                }
            }

            return emi;
        }

        private LoanPayment MapPayment(SqlDataReader dr)
        {
            return new LoanPayment
            {
                PaymentId = Convert.ToInt32(dr["PaymentId"]),
                EMIId = Convert.ToInt32(dr["EMIId"]),
                ApplicationId = Convert.ToInt32(dr["ApplicationId"]),
                CustomerId = Convert.ToInt32(dr["CustomerId"]),
                PaymentAmount = Convert.ToDecimal(dr["PaymentAmount"]),
                PaymentDate = Convert.ToDateTime(dr["PaymentDate"]),
                PaymentMode = dr["PaymentMode"]?.ToString() ?? "",
                TransactionReference = dr["TransactionReference"] == DBNull.Value ? null : dr["TransactionReference"].ToString(),
                PaymentStatus = dr["PaymentStatus"]?.ToString() ?? "Pending",
                CollectedBy = dr["CollectedBy"] == DBNull.Value ? null : Convert.ToInt32(dr["CollectedBy"]),
                Remarks = dr["Remarks"] == DBNull.Value ? null : dr["Remarks"].ToString(),
                CreatedDate = Convert.ToDateTime(dr["CreatedDate"])
            };
        }
    }
}