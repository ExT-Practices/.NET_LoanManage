using LoanManagement.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;

namespace LoanManagement.Controllers
{
    public class LoanVerificationController : Controller
    {
        string cs = "Data Source=DESKTOP-48DB0K2\\SQLEXPRESS;Initial Catalog=Loan;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

        public IActionResult Index()
        {
            List<LoanApplication> applications =
                new List<LoanApplication>();

            using (SqlConnection con =
                   new SqlConnection(cs))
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

                    ORDER BY la.ApplicationId DESC";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                con.Open();

                using (SqlDataReader dr =
                       cmd.ExecuteReader())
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

                        ViewData[$"CustomerName_{application.ApplicationId}"] =
                            dr["CustomerName"].ToString();

                        applications.Add(application);
                    }
                }
            }

            return View(applications);
        }

        public IActionResult Details(int id)
        {
            LoanApplication application = null;

            using (SqlConnection con =
                   new SqlConnection(cs))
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
                            dr["PhoneNumber"].ToString();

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

        public IActionResult CustomerDetails(int id)
        {
            Customer customer = null;

            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                string query = @"
                    SELECT
                        CustomerId,
                        FullName,
                        Email,
                        PhoneNumber,
                        Address,
                        CreatedDate
                    FROM Customers
                    WHERE CustomerId = @CustomerId";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@CustomerId", id);

                con.Open();

                using (SqlDataReader dr =
                       cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        customer = new Customer
                        {
                            CustomerId =
                                Convert.ToInt32(
                                    dr["CustomerId"]),

                            FullName =
                                dr["FullName"].ToString(),

                            Email =
                                dr["Email"].ToString(),

                            PhoneNumber =
                                dr["PhoneNumber"].ToString(),

                            Address =
                                dr["Address"] == DBNull.Value
                                ? null
                                : dr["Address"].ToString(),

                            CreatedDate =
                                Convert.ToDateTime(
                                    dr["CreatedDate"])
                        };
                    }
                }
            }

            if (customer == null)
            {
                return NotFound();
            }

            return View(customer);
        }

        public IActionResult LoanDetails(int id)
        {
            LoanApplication application = null;

            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                string query = @"
                    SELECT
                        la.ApplicationId,
                        la.CustomerId,
                        la.LoanTypeId,
                        lt.LoanTypeName,
                        la.LoanAmount,
                        la.Tenure,
                        la.InterestRate,
                        la.Purpose,
                        la.Status,
                        la.AppliedDate

                    FROM LoanApplications la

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
                            new LoanApplication
                            {
                                ApplicationId =
                                    Convert.ToInt32(
                                        dr["ApplicationId"]),

                                CustomerId =
                                    Convert.ToInt32(
                                        dr["CustomerId"]),

                                LoanTypeId =
                                    Convert.ToInt32(
                                        dr["LoanTypeId"]),

                                LoanAmount =
                                    Convert.ToDecimal(
                                        dr["LoanAmount"]),

                                Tenure =
                                    Convert.ToInt32(
                                        dr["Tenure"]),

                                InterestRate =
                                    Convert.ToDecimal(
                                        dr["InterestRate"]),

                                Purpose =
                                    dr["Purpose"] == DBNull.Value
                                    ? null
                                    : dr["Purpose"].ToString(),

                                Status =
                                    dr["Status"].ToString(),

                                AppliedDate =
                                    Convert.ToDateTime(
                                        dr["AppliedDate"])
                            };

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
        public IActionResult Documents(int id)
        {
            List<LoanDocument> documents =
                new List<LoanDocument>();

            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                string query = @"
                    SELECT
                        DocumentId,
                        ApplicationId,
                        CustomerId,
                        DocumentType,
                        FileName,
                        FilePath,
                        Status,
                        Remarks,
                        UploadedDate

                    FROM LoanDocuments

                    WHERE ApplicationId = @ApplicationId

                    ORDER BY DocumentId DESC";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@ApplicationId", id);

                con.Open();

                using (SqlDataReader dr =
                       cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        documents.Add(
                            new LoanDocument
                            {
                                DocumentId =
                                    Convert.ToInt32(
                                        dr["DocumentId"]),

                                ApplicationId =
                                    Convert.ToInt32(
                                        dr["ApplicationId"]),

                                CustomerId =
                                    Convert.ToInt32(
                                        dr["CustomerId"]),

                                DocumentType =
                                    dr["DocumentType"].ToString(),

                                FileName =
                                    dr["FileName"].ToString(),

                                FilePath =
                                    dr["FilePath"].ToString(),

                                Status =
                                    dr["Status"].ToString(),

                                Remarks =
                                    dr["Remarks"] == DBNull.Value
                                    ? null
                                    : dr["Remarks"].ToString(),

                                UploadedDate =
                                    Convert.ToDateTime(
                                        dr["UploadedDate"])
                            });
                    }
                }
            }

            ViewBag.ApplicationId = id;

            return View(documents);
        }

        [HttpGet]
        public IActionResult VerifyEligibility(int id)
        {
            ViewBag.ApplicationId = id;

            return View();
        }

        [HttpPost]
        public IActionResult VerifyEligibility(
    int id,
    bool incomeVerified,
    bool employmentVerified,
    string remarks)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
            UPDATE LoanVerifications
            SET
                IncomeVerified = @IncomeVerified,
                EmploymentVerified = @EmploymentVerified,
                Remarks = @Remarks
            WHERE ApplicationId = @ApplicationId";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@IncomeVerified",
                    incomeVerified);

                cmd.Parameters.AddWithValue(
                    "@EmploymentVerified",
                    employmentVerified);

                cmd.Parameters.AddWithValue(
                    "@Remarks",
                    (object?)remarks ?? DBNull.Value);

                cmd.Parameters.AddWithValue(
                    "@ApplicationId",
                    id);

                con.Open();

                cmd.ExecuteNonQuery();
            }

            return RedirectToAction(
                "Details",
                new { id = id });
        }
        [HttpPost]
        public IActionResult UpdateVerification(
    int id,
    string remarks)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
            UPDATE LoanVerifications
            SET Remarks = @Remarks
            WHERE VerificationId = @VerificationId";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@VerificationId", id);

                cmd.Parameters.AddWithValue(
                    "@Remarks",
                    (object?)remarks ?? DBNull.Value);

                con.Open();

                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Details", new { id = id });
        }
        [HttpPost]
        public IActionResult Verify(int id)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
            UPDATE LoanVerifications
            SET
                CustomerVerified = 1,
                DocumentVerified = 1,
                IncomeVerified = 1,
                EmploymentVerified = 1,
                BankDetailsVerified = 1,
                Status = 'Verified',
                VerificationDate = GETDATE()
            WHERE VerificationId = @VerificationId";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@VerificationId", id);

                con.Open();

                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }
        [HttpPost]
        public IActionResult Reject(
    int id,
    string remarks)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
            UPDATE LoanVerifications
            SET
                Status = 'Rejected',
                Remarks = @Remarks,
                VerificationDate = GETDATE()
            WHERE VerificationId = @VerificationId";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@VerificationId", id);

                cmd.Parameters.AddWithValue(
                    "@Remarks",
                    (object?)remarks ?? DBNull.Value);

                con.Open();

                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }
    }
}