using LoanManagement.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;

namespace LoanManagement.Controllers
{
    public class CustomerDocumentController : Controller
    {
        string cs = "Data Source=DESKTOP-48DB0K2\\SQLEXPRESS;Initial Catalog=Loan;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";


        public IActionResult Index(int applicationId)
        {
            int? customerId =
                HttpContext.Session.GetInt32("CustomerId");

            if (customerId == null)
            {
                return RedirectToAction("Login", "Account");
            }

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
                    WHERE CustomerId = @CustomerId
                    AND ApplicationId = @ApplicationId
                    ORDER BY DocumentId DESC";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@CustomerId",
                    customerId.Value);

                cmd.Parameters.AddWithValue(
                    "@ApplicationId",
                    applicationId);

                con.Open();

                using (SqlDataReader dr =
                       cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        documents.Add(new LoanDocument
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

            ViewBag.ApplicationId = applicationId;

            return View(documents);
        }

        [HttpGet]
        public IActionResult Upload(int applicationId)
        {
            int? customerId =
                HttpContext.Session.GetInt32("CustomerId");

            if (customerId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            ViewBag.ApplicationId = applicationId;

            return View();
        }

        [HttpPost]
        public IActionResult Upload(
            int ApplicationId,

            IFormFile? AadhaarCard,

            IFormFile? PANCard,

            IFormFile? AddressProof,

            IFormFile? IncomeProof,

            IFormFile? BankStatement,

            IFormFile? SalarySlip,

            IFormFile? EmploymentProof,

            IFormFile? PropertyDocuments,

            IFormFile? OtherDocuments,

            string? Remarks)
        {
            int? customerId =
                HttpContext.Session.GetInt32("CustomerId");

            if (customerId == null)
            {
                return RedirectToAction("Login", "Account");
            }



            bool validApplication = false;

            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                string query = @"
                    SELECT COUNT(*)
                    FROM LoanApplications
                    WHERE ApplicationId = @ApplicationId
                    AND CustomerId = @CustomerId";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@ApplicationId",
                    ApplicationId);

                cmd.Parameters.AddWithValue(
                    "@CustomerId",
                    customerId.Value);

                con.Open();

                int count =
                    Convert.ToInt32(
                        cmd.ExecuteScalar());

                validApplication = count > 0;
            }


            if (!validApplication)
            {
                return NotFound();
            }


            SaveDocument(
                ApplicationId,
                customerId.Value,
                "Aadhaar Card",
                AadhaarCard,
                Remarks);

            SaveDocument(
                ApplicationId,
                customerId.Value,
                "PAN Card",
                PANCard,
                Remarks);

            SaveDocument(
                ApplicationId,
                customerId.Value,
                "Address Proof",
                AddressProof,
                Remarks);

            SaveDocument(
                ApplicationId,
                customerId.Value,
                "Income Proof",
                IncomeProof,
                Remarks);

            SaveDocument(
                ApplicationId,
                customerId.Value,
                "Bank Statement",
                BankStatement,
                Remarks);

            SaveDocument(
                ApplicationId,
                customerId.Value,
                "Salary Slip",
                SalarySlip,
                Remarks);

            SaveDocument(
                ApplicationId,
                customerId.Value,
                "Employment Proof",
                EmploymentProof,
                Remarks);

            SaveDocument(
                ApplicationId,
                customerId.Value,
                "Property Documents",
                PropertyDocuments,
                Remarks);

            SaveDocument(
                ApplicationId,
                customerId.Value,
                "Other Documents",
                OtherDocuments,
                Remarks);


            return RedirectToAction(
                "Index",
                new
                {
                    applicationId = ApplicationId
                });
        }


        private void SaveDocument(
            int applicationId,
            int customerId,
            string documentType,
            IFormFile? file,
            string? remarks)
        {
            if (file == null || file.Length == 0)
            {
                return;
            }



            string folderPath =
                Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot",
                    "uploads",
                    "customer-documents");


            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }


            string newFileName =
                Guid.NewGuid().ToString()
                + Path.GetExtension(
                    file.FileName);


            string physicalPath =
                Path.Combine(
                    folderPath,
                    newFileName);


            using (FileStream stream =
                   new FileStream(
                       physicalPath,
                       FileMode.Create))
            {
                file.CopyTo(stream);
            }


            string dbPath =
                "/uploads/customer-documents/"
                + newFileName;


            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                string query = @"
                    INSERT INTO LoanDocuments
                    (
                        ApplicationId,
                        CustomerId,
                        DocumentType,
                        FileName,
                        FilePath,
                        Status,
                        Remarks,
                        UploadedDate
                    )
                    VALUES
                    (
                        @ApplicationId,
                        @CustomerId,
                        @DocumentType,
                        @FileName,
                        @FilePath,
                        'Pending',
                        @Remarks,
                        GETDATE()
                    )";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@ApplicationId",
                    applicationId);

                cmd.Parameters.AddWithValue(
                    "@CustomerId",
                    customerId);

                cmd.Parameters.AddWithValue(
                    "@DocumentType",
                    documentType);

                cmd.Parameters.AddWithValue(
                    "@FileName",
                    file.FileName);

                cmd.Parameters.AddWithValue(
                    "@FilePath",
                    dbPath);

                cmd.Parameters.AddWithValue(
                    "@Remarks",
                    (object?)remarks
                    ?? DBNull.Value);

                con.Open();

                cmd.ExecuteNonQuery();
            }
        }

        public IActionResult Download(int id)
        {
            int? customerId =
                HttpContext.Session.GetInt32("CustomerId");

            if (customerId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            string filePath = "";
            string fileName = "";

            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                string query = @"
                    SELECT
                        FilePath,
                        FileName
                    FROM LoanDocuments
                    WHERE DocumentId = @DocumentId
                    AND CustomerId = @CustomerId";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@DocumentId",
                    id);

                cmd.Parameters.AddWithValue(
                    "@CustomerId",
                    customerId.Value);

                con.Open();

                using (SqlDataReader dr =
                       cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        filePath =
                            dr["FilePath"].ToString();

                        fileName =
                            dr["FileName"].ToString();
                    }
                }
            }


            if (string.IsNullOrEmpty(filePath))
            {
                return NotFound();
            }


            string physicalPath =
                Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot",
                    filePath.TrimStart('/')
                    .Replace("/", "\\"));


            if (!System.IO.File.Exists(
                physicalPath))
            {
                return NotFound();
            }


            byte[] bytes =
                System.IO.File.ReadAllBytes(
                    physicalPath);


            return File(
                bytes,
                "application/octet-stream",
                fileName);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            int? customerId =
                HttpContext.Session.GetInt32("CustomerId");

            if (customerId == null)
            {
                return RedirectToAction("Login", "Account");
            }


            string filePath = "";

            int applicationId = 0;

            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                string query = @"
                    SELECT
                        FilePath,
                        ApplicationId
                    FROM LoanDocuments
                    WHERE DocumentId = @DocumentId
                    AND CustomerId = @CustomerId";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@DocumentId",
                    id);

                cmd.Parameters.AddWithValue(
                    "@CustomerId",
                    customerId.Value);

                con.Open();

                using (SqlDataReader dr =
                       cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        filePath =
                            dr["FilePath"].ToString();

                        applicationId =
                            Convert.ToInt32(
                                dr["ApplicationId"]);
                    }
                }
            }


            if (applicationId == 0)
            {
                return NotFound();
            }
            if (!string.IsNullOrEmpty(filePath))
            {
                string physicalPath =
                    Path.Combine(
                        Directory.GetCurrentDirectory(),
                        "wwwroot",
                        filePath.TrimStart('/')
                        .Replace("/", "\\"));


                if (System.IO.File.Exists(
                    physicalPath))
                {
                    System.IO.File.Delete(
                        physicalPath);
                }
            }

            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                string query = @"
                    DELETE FROM LoanDocuments
                    WHERE DocumentId = @DocumentId
                    AND CustomerId = @CustomerId";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@DocumentId",
                    id);

                cmd.Parameters.AddWithValue(
                    "@CustomerId",
                    customerId.Value);

                con.Open();

                cmd.ExecuteNonQuery();
            }


            return RedirectToAction(
                "Index",
                new
                {
                    applicationId = applicationId
                });
        }
    }
}