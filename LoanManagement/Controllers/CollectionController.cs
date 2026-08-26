using LoanManagement.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;

namespace LoanManagement.Controllers
{
    public class CollectionController : Controller
    {
        string cs = "Data Source=DESKTOP-48DB0K2\\SQLEXPRESS;Initial Catalog=Loan;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

        public IActionResult Index()
        {
            List<EMISchedule> list = new List<EMISchedule>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"SELECT *FROM EMISchedules ORDER BY DueDate";

                SqlCommand cmd = new SqlCommand(query, con);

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

        public IActionResult Upcoming()
        {
            List<EMISchedule> list = new List<EMISchedule>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"SELECT * FROM EMISchedules WHERE Status = 'Pending' AND DueDate >= CAST(GETDATE() AS DATE) ORDER BY DueDate";

                SqlCommand cmd = new SqlCommand(query, con);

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
            List<EMISchedule> list = GetByStatus("Pending");

            return View(list);
        }


   
        public IActionResult Overdue()
        {
            List<EMISchedule> list = new List<EMISchedule>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"SELECT * FROM EMISchedules WHERE Status = 'Pending' AND DueDate < CAST(GETDATE() AS DATE) ORDER BY DueDate";

                SqlCommand cmd = new SqlCommand(query, con);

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


      

        [HttpGet]
        public IActionResult RecordPayment(int id)
        {
            EMISchedule? emi = GetEMI(id);

            if (emi == null)
            {
                return NotFound();
            }

            return View(emi);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RecordPayment(
            int emiId,
            decimal paidAmount,
            DateTime paymentDate,
            string? remarks)
        {
            EMISchedule? emi = GetEMI(emiId);

            if (emi == null)
            {
                return NotFound();
            }

            if (paidAmount <= 0)
            {
                TempData["Error"] ="Payment amount must be greater than 0.";

                return RedirectToAction("RecordPayment",new { id = emiId });
            }

            if (paidAmount > emi.RemainingAmount)
            {
                TempData["Error"] ="Payment amount cannot be greater than remaining amount.";

                return RedirectToAction("RecordPayment", new { id = emiId });
            }


            decimal totalPaid =emi.PaidAmount + paidAmount;

            decimal remaining =emi.EMIAmount - totalPaid;

            string status;

            if (remaining <= 0)
            {
                remaining = 0;
                status = "Paid";
            }
            else
            {
                status = "Partially Paid";
            }


            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                string query = @"UPDATE EMISchedules SET
                        PaidAmount = @PaidAmount,
                        RemainingAmount = @RemainingAmount,
                        PaymentDate = @PaymentDate,
                        Status = @Status,
                        Remarks = @Remarks
                    WHERE EMIId = @EMIId";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@PaidAmount",totalPaid);

                cmd.Parameters.AddWithValue("@RemainingAmount",remaining);

                cmd.Parameters.AddWithValue("@PaymentDate",paymentDate);

                cmd.Parameters.AddWithValue("@Status",status);

                cmd.Parameters.AddWithValue("@Remarks", (object?)remarks ??DBNull.Value);

                cmd.Parameters.AddWithValue("@EMIId",emiId);

                con.Open();

                cmd.ExecuteNonQuery();
            }

            TempData["Success"] ="Payment recorded successfully.";

            return RedirectToAction("Index");
        }


        [HttpGet]
        public IActionResult ContactCustomer(int id)
        {
            EMISchedule? emi = GetEMI(id);

            if (emi == null)
            {
                return NotFound();
            }

            return View(emi);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ContactCustomer(int emiId,string remarks)
        {
            using (SqlConnection con =new SqlConnection(cs))
            {
                string query = @"UPDATE EMISchedules SET Remarks = @Remarks WHERE EMIId = @EMIId";

                SqlCommand cmd =new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@Remarks",remarks);

                cmd.Parameters.AddWithValue("@EMIId",emiId);

                con.Open();

                cmd.ExecuteNonQuery();
            }

            TempData["Success"] ="Collection remark added successfully.";

            return RedirectToAction("Index");
        }


        [HttpGet]
        public IActionResult AddRemark(int id)
        {
            EMISchedule? emi = GetEMI(id);

            if (emi == null)
            {
                return NotFound();
            }

            return View(emi);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddRemark(int emiId,string remarks)
        {
            using (SqlConnection con =new SqlConnection(cs))
            {
                string query = @"UPDATE EMISchedules SET Remarks = @Remarks WHERE EMIId = @EMIId";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@Remarks",
                    remarks);

                cmd.Parameters.AddWithValue(
                    "@EMIId",
                    emiId);

                con.Open();

                cmd.ExecuteNonQuery();
            }

            TempData["Success"] =
                "Remark saved successfully.";

            return RedirectToAction("Index");
        }

        public IActionResult Defaulters()
        {
            List<EMISchedule> list =
                new List<EMISchedule>();

            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                string query = @"
                    SELECT *
                    FROM EMISchedules
                    WHERE
                        (
                            Status = 'Pending'
                            AND DueDate < CAST(GETDATE() AS DATE)
                        )
                        OR Status = 'Partially Paid'
                    ORDER BY DueDate";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                con.Open();

                using (SqlDataReader dr =
                       cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(MapEMI(dr));
                    }
                }
            }

            return View(list);
        }

        private EMISchedule? GetEMI(int id)
        {
            EMISchedule? emi = null;

            using (SqlConnection con =new SqlConnection(cs))
            {
                string query = @"SELECT *FROM EMISchedules WHERE EMIId = @EMIId";

                SqlCommand cmd =new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@EMIId",id);

                con.Open();

                using (SqlDataReader dr =cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        emi = MapEMI(dr);
                    }
                }
            }

            return emi;
        }

        private List<EMISchedule> GetByStatus(string status)
        {
            List<EMISchedule> list =new List<EMISchedule>();

            using (SqlConnection con =new SqlConnection(cs))
            {
                string query = @"
                    SELECT *
                    FROM EMISchedules
                    WHERE Status = @Status
                    ORDER BY DueDate";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@Status",status);

                con.Open();

                using (SqlDataReader dr =cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(MapEMI(dr));
                    }
                }
            }

            return list;
        }

        private EMISchedule MapEMI(
            SqlDataReader dr)
        {
            return new EMISchedule
            {
                EMIId =
                    Convert.ToInt32(
                        dr["EMIId"]),

                ApplicationId =
                    Convert.ToInt32(
                        dr["ApplicationId"]),

                CustomerId =
                    Convert.ToInt32(
                        dr["CustomerId"]),

                EMINumber =
                    Convert.ToInt32(
                        dr["EMINumber"]),

                DueDate =
                    Convert.ToDateTime(
                        dr["DueDate"]),

                EMIAmount =
                    Convert.ToDecimal(
                        dr["EMIAmount"]),

                PrincipalAmount =
                    Convert.ToDecimal(
                        dr["PrincipalAmount"]),

                InterestAmount =
                    Convert.ToDecimal(
                        dr["InterestAmount"]),

                PaidAmount =
                    Convert.ToDecimal(
                        dr["PaidAmount"]),

                RemainingAmount =
                    Convert.ToDecimal(
                        dr["RemainingAmount"]),

                PaymentDate =
                    dr["PaymentDate"] == DBNull.Value
                    ? null
                    : Convert.ToDateTime(
                        dr["PaymentDate"]),

                Status =
                    dr["Status"]?.ToString()
                    ?? "Pending",

                Remarks =
                    dr["Remarks"] == DBNull.Value
                    ? null
                    : dr["Remarks"].ToString()
            };
        }
    }
}