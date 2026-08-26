using LoanManagement.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;

namespace LoanManagement.Controllers
{
    public class AdminLoanApplicationController : Controller
    {
        string cs = "Data Source=DESKTOP-48DB0K2\\SQLEXPRESS;Initial Catalog=Loan;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";



        public IActionResult Index(string search, string status)
        {
            List<LoanApplication> applications =
                new List<LoanApplication>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
                    SELECT
                        la.ApplicationId,
                        la.CustomerId,
                        c.FullName AS CustomerName,
                        la.LoanTypeId,
                        lt.LoanTypeName,
                        la.LoanAmount,
                        la.Tenure,
                        la.InterestRate,
                        la.Purpose,
                        la.Status,
                        la.AppliedDate
                    FROM LoanApplications la

                    INNER JOIN Customers c
                        ON la.CustomerId = c.CustomerId

                    INNER JOIN LoanTypes lt
                        ON la.LoanTypeId = lt.LoanTypeId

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

                SqlCommand cmd = new SqlCommand(query, con);

                search = search ?? "";
                status = status ?? "";

                cmd.Parameters.AddWithValue(
                    "@Search", search);

                cmd.Parameters.AddWithValue(
                    "@SearchText", "%" + search + "%");

                cmd.Parameters.AddWithValue(
                    "@Status", status);

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        LoanApplication application =
                            new LoanApplication();

                        application.ApplicationId =
                            Convert.ToInt32(
                                dr["ApplicationId"]);

                        application.CustomerId =
                            Convert.ToInt32(
                                dr["CustomerId"]);

                        application.LoanTypeId =
                            Convert.ToInt32(
                                dr["LoanTypeId"]);

                        application.LoanAmount =
                            Convert.ToDecimal(
                                dr["LoanAmount"]);

                        application.Tenure =
                            Convert.ToInt32(
                                dr["Tenure"]);

                        application.InterestRate =
                            Convert.ToDecimal(
                                dr["InterestRate"]);

                        application.Purpose =
                            dr["Purpose"] == DBNull.Value
                            ? null
                            : dr["Purpose"].ToString();

                        application.Status =
                            dr["Status"].ToString();

                        application.AppliedDate =
                            Convert.ToDateTime(
                                dr["AppliedDate"]);

                        applications.Add(application);
                    }
                }
            }

            ViewBag.Search = search;
            ViewBag.Status = status;

            return View(applications);
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            LoanApplication application = null;

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
                    SELECT
                        la.ApplicationId,
                        la.CustomerId,
                        c.FullName AS CustomerName,
                        c.Email,
                        c.PhoneNumber,

                        la.LoanTypeId,
                        lt.LoanTypeName,

                        la.LoanAmount,
                        la.Tenure,
                        la.InterestRate,
                        la.Purpose,
                        la.Status,
                        la.AppliedDate

                    FROM LoanApplications la

                    INNER JOIN Customers c
                        ON la.CustomerId = c.CustomerId

                    INNER JOIN LoanTypes lt
                        ON la.LoanTypeId = lt.LoanTypeId

                    WHERE la.ApplicationId = @ApplicationId";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@ApplicationId", id);

                con.Open();

                using (SqlDataReader dr =
                       cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        application =
                            new LoanApplication();

                        application.ApplicationId =
                            Convert.ToInt32(
                                dr["ApplicationId"]);

                        application.CustomerId =
                            Convert.ToInt32(
                                dr["CustomerId"]);

                        application.LoanTypeId =
                            Convert.ToInt32(
                                dr["LoanTypeId"]);

                        application.LoanAmount =
                            Convert.ToDecimal(
                                dr["LoanAmount"]);

                        application.Tenure =
                            Convert.ToInt32(
                                dr["Tenure"]);

                        application.InterestRate =
                            Convert.ToDecimal(
                                dr["InterestRate"]);

                        application.Purpose =
                            dr["Purpose"] == DBNull.Value
                            ? null
                            : dr["Purpose"].ToString();

                        application.Status =
                            dr["Status"].ToString();

                        application.AppliedDate =
                            Convert.ToDateTime(
                                dr["AppliedDate"]);

                        ViewBag.CustomerName =
                            dr["CustomerName"].ToString();

                        ViewBag.Email =
                            dr["Email"].ToString();

                        ViewBag.PhoneNumber =
                            dr["PhoneNumber"] == DBNull.Value
                            ? ""
                            : dr["PhoneNumber"].ToString();

                        ViewBag.LoanTypeName =
                            dr["LoanTypeName"].ToString();
                    }
                }
            }

            if (application == null)
            {
                return NotFound();
            }

            return View(application);
        }


      
        [HttpPost]
        public IActionResult Approve(int id)
        {
            UpdateStatus(id, "Approved");

            return RedirectToAction("Index");
        }


        [HttpPost]
        public IActionResult Reject(int id)
        {
            UpdateStatus(id, "Rejected");

            return RedirectToAction("Index");
        }



        [HttpPost]
        public IActionResult Disburse(int id)
        {
            UpdateStatus(id, "Disbursed");

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
                    INSERT INTO LoanDisbursements
                    (
                        ApplicationId,
                        CustomerId,
                        ApprovedLoanAmount,
                        DisbursementAmount,
                        DisbursementDate,
                        DisbursementMode,
                        AccountNumber,
                        TransactionReference,
                        Status,
                        Remarks
                    )
                    SELECT
                        la.ApplicationId,
                        la.CustomerId,
                        la.LoanAmount,
                        la.LoanAmount,
                        GETDATE(),
                        'Bank Transfer',
                        'ACC-' + CAST(la.CustomerId AS NVARCHAR) + '009',
                        'TXN-DSB-' + CAST(la.ApplicationId AS NVARCHAR),
                        'Disbursed',
                        'Disbursed via Admin Portal'
                    FROM LoanApplications la
                    WHERE la.ApplicationId = @ApplicationId
                    AND NOT EXISTS (SELECT 1 FROM LoanDisbursements ld WHERE ld.ApplicationId = @ApplicationId)";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@ApplicationId", id);
                con.Open();
                cmd.ExecuteNonQuery();
            }

            TempData["Success"] = "Loan disbursed successfully and recorded in Loan Disbursement Registry.";

            return RedirectToAction("Index", "LoanDisbursement");
        }

        private void UpdateStatus(int id, string status)
        {
            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                string query = @"
                    UPDATE LoanApplications
                    SET Status = @Status
                    WHERE ApplicationId = @ApplicationId";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@ApplicationId", id);

                cmd.Parameters.AddWithValue(
                    "@Status", status);

                con.Open();

                cmd.ExecuteNonQuery();
            }
        }
    }
}