using LoanManagement.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;

namespace LoanManagement.Controllers
{
    public class CollectionPaymentController : Controller
    {
        string cs = "Data Source=DESKTOP-48DB0K2\\SQLEXPRESS;Initial Catalog=Loan;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

        public IActionResult Index()
        {
            List<LoanPayment> payments = new();

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
                    SELECT *
                    FROM LoanPayments
                    ORDER BY CreatedDate DESC";

                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        payments.Add(MapPayment(dr));
                    }
                }
            }

            return View(payments);
        }


        public IActionResult Details(int id)
        {
            LoanPayment? payment = GetPayment(id);

            if (payment == null)
                return NotFound();

            return View(payment);
        }


        [HttpGet]
        public IActionResult VerifyPayment(int id)
        {
            LoanPayment? payment = GetPayment(id);

            if (payment == null)
                return NotFound();

            return View(payment);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult VerifyPayment(
            int paymentId,
            string status,
            string? remarks)
        {
            LoanPayment? payment = GetPayment(paymentId);

            if (payment == null)
                return NotFound();

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
                    UPDATE LoanPayments
                    SET
                        PaymentStatus = @Status,
                        Remarks = @Remarks
                    WHERE PaymentId = @PaymentId";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@Status", status);

                cmd.Parameters.AddWithValue(
                    "@Remarks",
                    (object?)remarks ?? DBNull.Value);

                cmd.Parameters.AddWithValue(
                    "@PaymentId", paymentId);

                con.Open();

                cmd.ExecuteNonQuery();
            }

            if (status == "Success")
            {
                UpdateEMISchedule(payment);
            }

            TempData["Success"] =
                "Payment verified successfully.";

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult UpdateStatus(int id)
        {
            LoanPayment? payment = GetPayment(id);

            if (payment == null)
                return NotFound();

            return View(payment);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateStatus(
            int paymentId,
            string status)
        {
            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                string query = @"
                    UPDATE LoanPayments
                    SET PaymentStatus = @Status
                    WHERE PaymentId = @PaymentId";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@Status", status);

                cmd.Parameters.AddWithValue(
                    "@PaymentId", paymentId);

                con.Open();

                cmd.ExecuteNonQuery();
            }

            TempData["Success"] =
                "Payment status updated successfully.";

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult AddRemark(int id)
        {
            LoanPayment? payment = GetPayment(id);

            if (payment == null)
                return NotFound();

            return View(payment);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddRemark(
            int paymentId,
            string remarks)
        {
            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                string query = @"
                    UPDATE LoanPayments
                    SET Remarks = @Remarks
                    WHERE PaymentId = @PaymentId";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@Remarks", remarks);

                cmd.Parameters.AddWithValue(
                    "@PaymentId", paymentId);

                con.Open();

                cmd.ExecuteNonQuery();
            }

            TempData["Success"] =
                "Collection remark added successfully.";

            return RedirectToAction("Details",
                new { id = paymentId });
        }


        private LoanPayment? GetPayment(int id)
        {
            LoanPayment? payment = null;

            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                string query = @"
                    SELECT *
                    FROM LoanPayments
                    WHERE PaymentId = @PaymentId";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@PaymentId", id);

                con.Open();

                using (SqlDataReader dr =
                       cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        payment = MapPayment(dr);
                    }
                }
            }

            return payment;
        }
        private void UpdateEMISchedule(
            LoanPayment payment)
        {
            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                con.Open();

                // Get current EMI
                decimal oldPaid = 0;
                decimal remaining = 0;

                string selectQuery = @"
                    SELECT PaidAmount, RemainingAmount
                    FROM EMISchedules
                    WHERE EMIId = @EMIId";

                SqlCommand selectCmd =
                    new SqlCommand(
                        selectQuery, con);

                selectCmd.Parameters.AddWithValue(
                    "@EMIId", payment.EMIId);

                using (SqlDataReader dr =
                       selectCmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        oldPaid =
                            Convert.ToDecimal(
                                dr["PaidAmount"]);

                        remaining =
                            Convert.ToDecimal(
                                dr["RemainingAmount"]);
                    }
                }

                decimal newPaid =
                    oldPaid + payment.PaymentAmount;

                decimal newRemaining =
                    remaining - payment.PaymentAmount;

                if (newRemaining < 0)
                    newRemaining = 0;

                string emiStatus =
                    newRemaining == 0
                    ? "Paid"
                    : "Partially Paid";

                string updateQuery = @"
                    UPDATE EMISchedules
                    SET
                        PaidAmount = @PaidAmount,
                        RemainingAmount = @RemainingAmount,
                        PaymentDate = @PaymentDate,
                        Status = @Status
                    WHERE EMIId = @EMIId";

                SqlCommand updateCmd =
                    new SqlCommand(
                        updateQuery, con);

                updateCmd.Parameters.AddWithValue(
                    "@PaidAmount", newPaid);

                updateCmd.Parameters.AddWithValue(
                    "@RemainingAmount",
                    newRemaining);

                updateCmd.Parameters.AddWithValue(
                    "@PaymentDate",
                    payment.PaymentDate);

                updateCmd.Parameters.AddWithValue(
                    "@Status", emiStatus);

                updateCmd.Parameters.AddWithValue(
                    "@EMIId", payment.EMIId);

                updateCmd.ExecuteNonQuery();
            }
        }

        private LoanPayment MapPayment(
            SqlDataReader dr)
        {
            return new LoanPayment
            {
                PaymentId =
                    Convert.ToInt32(
                        dr["PaymentId"]),

                EMIId =
                    Convert.ToInt32(
                        dr["EMIId"]),

                ApplicationId =
                    Convert.ToInt32(
                        dr["ApplicationId"]),

                CustomerId =
                    Convert.ToInt32(
                        dr["CustomerId"]),

                PaymentAmount =
                    Convert.ToDecimal(
                        dr["PaymentAmount"]),

                PaymentDate =
                    Convert.ToDateTime(
                        dr["PaymentDate"]),

                PaymentMode =
                    dr["PaymentMode"]?.ToString()
                    ?? "",

                TransactionReference =
                    dr["TransactionReference"]
                    == DBNull.Value
                    ? null
                    : dr["TransactionReference"].ToString(),

                PaymentStatus =
                    dr["PaymentStatus"]?.ToString()
                    ?? "Pending",

                CollectedBy =dr["CollectedBy"] == DBNull.Value ? null: Convert.ToInt32(dr["CollectedBy"]),

                Remarks =dr["Remarks"] == DBNull.Value? null: dr["Remarks"].ToString(),

                CreatedDate =Convert.ToDateTime(dr["CreatedDate"])
            };
        }
    }
}