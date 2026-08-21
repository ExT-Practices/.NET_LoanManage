using LoanManagement.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;

namespace LoanManagement.Controllers
{
    public class CustomerLoanController : Controller
    {
        string cs = "Data Source=DESKTOP-48DB0K2\\SQLEXPRESS;Initial Catalog=Loan;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

        private int? GetOrSetCustomerId()
        {
            int? customerId = HttpContext.Session.GetInt32("CustomerId");
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (customerId == null && userId != null)
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();
                    string selectQuery = "SELECT CustomerId, FullName, Email, PhoneNumber, City, State FROM Customers WHERE UserId = @UserId";
                    using (SqlCommand cmd = new SqlCommand(selectQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@UserId", userId.Value);
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                customerId = Convert.ToInt32(dr["CustomerId"]);
                                HttpContext.Session.SetInt32("CustomerId", customerId.Value);
                                ViewBag.CustomerName = dr["FullName"].ToString();
                                ViewBag.CustomerEmail = dr["Email"].ToString();
                                ViewBag.CustomerPhone = dr["PhoneNumber"] != DBNull.Value ? dr["PhoneNumber"].ToString() : "";
                                ViewBag.CustomerCity = dr["City"] != DBNull.Value ? dr["City"].ToString() : "";
                            }
                        }
                    }

                    if (customerId == null)
                    {
                        string userQuery = "SELECT FullName, Email FROM Users WHERE UserId = @UserId";
                        string fullName = "";
                        string email = "";
                        using (SqlCommand cmdUser = new SqlCommand(userQuery, con))
                        {
                            cmdUser.Parameters.AddWithValue("@UserId", userId.Value);
                            using (SqlDataReader drUser = cmdUser.ExecuteReader())
                            {
                                if (drUser.Read())
                                {
                                    fullName = drUser["FullName"].ToString() ?? "";
                                    email = drUser["Email"].ToString() ?? "";
                                }
                            }
                        }

                        if (!string.IsNullOrEmpty(email))
                        {
                            string insertQuery = @"INSERT INTO Customers (UserId, FullName, Email, IsActive, CreatedDate)
                                                   OUTPUT INSERTED.CustomerId
                                                   VALUES (@UserId, @FullName, @Email, 1, GETDATE())";
                            using (SqlCommand cmdInsert = new SqlCommand(insertQuery, con))
                            {
                                cmdInsert.Parameters.AddWithValue("@UserId", userId.Value);
                                cmdInsert.Parameters.AddWithValue("@FullName", fullName);
                                cmdInsert.Parameters.AddWithValue("@Email", email);
                                object newId = cmdInsert.ExecuteScalar();
                                if (newId != null)
                                {
                                    customerId = Convert.ToInt32(newId);
                                    HttpContext.Session.SetInt32("CustomerId", customerId.Value);
                                    ViewBag.CustomerName = fullName;
                                    ViewBag.CustomerEmail = email;
                                }
                            }
                        }
                    }
                }
            }

            return customerId;
        }

        public IActionResult Index()
        {
            int? customerId = GetOrSetCustomerId();

            if (customerId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            List<LoanApplication> applications = new List<LoanApplication>();

            using (SqlConnection con = new SqlConnection(cs))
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
                    INNER JOIN LoanTypes lt ON la.LoanTypeId = lt.LoanTypeId
                    WHERE la.CustomerId = @CustomerId
                    ORDER BY la.ApplicationId DESC";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerId", customerId.Value);

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        LoanApplication application = new LoanApplication();
                        application.ApplicationId = Convert.ToInt32(dr["ApplicationId"]);
                        application.CustomerId = Convert.ToInt32(dr["CustomerId"]);
                        application.LoanTypeId = Convert.ToInt32(dr["LoanTypeId"]);
                        application.LoanAmount = Convert.ToDecimal(dr["LoanAmount"]);
                        application.Tenure = Convert.ToInt32(dr["Tenure"]);
                        application.InterestRate = Convert.ToDecimal(dr["InterestRate"]);
                        application.Purpose = dr["Purpose"] == DBNull.Value ? null : dr["Purpose"].ToString();
                        application.Status = dr["Status"].ToString() ?? "Pending";
                        application.AppliedDate = Convert.ToDateTime(dr["AppliedDate"]);

                        applications.Add(application);
                    }
                }
            }

            LoadLoanTypes();
            return View(applications);
        }

        [HttpGet]
        public IActionResult Create()
        {
            int? customerId =
                HttpContext.Session.GetInt32("CustomerId");

            if (customerId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            LoadLoanTypes();

            return View();
        }


        private void LoadLoanTypes()
        {
            List<LoanType> loanTypes =
                new List<LoanType>();

            using (SqlConnection con =new SqlConnection(cs))
            {
                string query = @"
                    SELECT
                        LoanTypeId,
                        LoanTypeName,
                        InterestRate,
                        MinTenure,
                        MaxTenure
                    FROM LoanTypes
                    WHERE IsActive = 1
                    ORDER BY LoanTypeName";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        LoanType loanType =new LoanType();

                        loanType.LoanTypeId =Convert.ToInt32(dr["LoanTypeId"]);

                        loanType.LoanTypeName =dr["LoanTypeName"].ToString();

                        loanType.InterestRate =Convert.ToDecimal(dr["InterestRate"]);

                        loanType.MinTenure =Convert.ToInt32( dr["MinTenure"]);

                        loanType.MaxTenure =Convert.ToInt32(dr["MaxTenure"]);

                        loanTypes.Add(loanType);
                    }
                }
            }

            ViewBag.LoanTypes = loanTypes;
        }


      
        [HttpGet]
        public IActionResult GetLoanType(int id)
        {
            using (SqlConnection con =new SqlConnection(cs))
            {
                string query = @"
                    SELECT
                        LoanTypeId,
                        LoanTypeName,
                        InterestRate,
                        MinTenure,
                        MaxTenure
                    FROM LoanTypes
                    WHERE LoanTypeId = @LoanTypeId
                    AND IsActive = 1";

                SqlCommand cmd =new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@LoanTypeId",id);

                con.Open();

                using (SqlDataReader dr =cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        return Json(new
                        {
                            loanTypeId =Convert.ToInt32(dr["LoanTypeId"]),

                            loanTypeName =dr["LoanTypeName"].ToString(),

                            interestRate =Convert.ToDecimal(dr["InterestRate"]),

                            minTenure =Convert.ToInt32(dr["MinTenure"]),

                            maxTenure =Convert.ToInt32(dr["MaxTenure"])
                        });
                    }
                }
            }

            return NotFound();
        }

        [HttpPost]
        public IActionResult Submit(
            LoanApplication application)
        {
            int? customerId =
                HttpContext.Session.GetInt32("CustomerId");

            if (customerId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            LoadLoanTypes();

            if (application.LoanTypeId <= 0)
            {
                ModelState.AddModelError("LoanTypeId","Please select loan type.");
            }

            if (application.LoanAmount <= 0)
            {
                ModelState.AddModelError("LoanAmount","Please enter valid loan amount.");
            }

            if (application.Tenure <= 0)
            {
                ModelState.AddModelError( "Tenure","Please enter valid tenure.");
            }

            if (!ModelState.IsValid)
            {
                return View("Create", application);
            }


            decimal interestRate = 0;

            int minTenure = 0;
            int maxTenure = 0;

            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                string query = @" SELECT InterestRate, MinTenure,MaxTenure FROM LoanTypes  WHERE LoanTypeId = @LoanTypeId AND IsActive = 1";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue( "@LoanTypeId", application.LoanTypeId);

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        interestRate = Convert.ToDecimal(dr["InterestRate"]);

                        minTenure =Convert.ToInt32(dr["MinTenure"]);

                        maxTenure =Convert.ToInt32(dr["MaxTenure"]);
                    }
                    else
                    {
                        ModelState.AddModelError("LoanTypeId","Invalid loan type.");

                        return View("Create", application);
                    }
                }
            }


            if (application.Tenure < minTenure ||
                application.Tenure > maxTenure)
            {
                ModelState.AddModelError("Tenure", $"Tenure must be between {minTenure} and {maxTenure} months.");

                return View("Create",
                    application);
            }


            using (SqlConnection con =new SqlConnection(cs))
            {
                string query = @"INSERT INTO LoanApplications
                    (
                        CustomerId,
                        LoanTypeId,
                        LoanAmount,
                        Tenure,
                        InterestRate,
                        Purpose,
                        Status,
                        AppliedDate
                    )
                    VALUES
                    (
                        @CustomerId,
                        @LoanTypeId,
                        @LoanAmount,
                        @Tenure,
                        @InterestRate,
                        @Purpose,
                        'Pending',
                        GETDATE()
                    )";

                SqlCommand cmd =new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@CustomerId",customerId.Value);

                cmd.Parameters.AddWithValue("@LoanTypeId",application.LoanTypeId);

                cmd.Parameters.AddWithValue("@LoanAmount",application.LoanAmount);

                cmd.Parameters.AddWithValue("@Tenure",application.Tenure);

                cmd.Parameters.AddWithValue("@InterestRate",interestRate);

                cmd.Parameters.AddWithValue("@Purpose", (object?)application.Purpose  ?? DBNull.Value);

                con.Open();

                cmd.ExecuteNonQuery();
            }


            return RedirectToAction("Index");
        }



        [HttpGet]
        public IActionResult Status(int id)
        {
            int? customerId =HttpContext.Session.GetInt32("CustomerId");

            if (customerId == null)
            {
                return RedirectToAction("Login", "Account");
            }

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

                    WHERE la.ApplicationId = @ApplicationId
                    AND la.CustomerId = @CustomerId";

                SqlCommand cmd =new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@ApplicationId",id);

                cmd.Parameters.AddWithValue("@CustomerId", customerId.Value);

                con.Open();

                using (SqlDataReader dr =cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        application =new LoanApplication();

                        application.ApplicationId =Convert.ToInt32(dr["ApplicationId"]);

                        application.CustomerId =Convert.ToInt32(dr["CustomerId"]);

                        application.LoanTypeId =Convert.ToInt32(dr["LoanTypeId"]);

                        application.LoanAmount =Convert.ToDecimal(dr["LoanAmount"]);

                        application.Tenure =Convert.ToInt32(dr["Tenure"]);

                        application.InterestRate =Convert.ToDecimal(dr["InterestRate"]);

                        application.Purpose =dr["Purpose"] == DBNull.Value? null : dr["Purpose"].ToString();

                        application.Status =dr["Status"].ToString();

                        application.AppliedDate =Convert.ToDateTime(dr["AppliedDate"]);

                        ViewBag.LoanTypeName =dr["LoanTypeName"].ToString();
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
        public IActionResult Delete(int id)
        {
            int? customerId = GetOrSetCustomerId();

            if (customerId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = "DELETE FROM LoanApplications WHERE ApplicationId = @ApplicationId AND CustomerId = @CustomerId";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@ApplicationId", id);
                cmd.Parameters.AddWithValue("@CustomerId", customerId.Value);

                con.Open();
                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    TempData["Success"] = $"Loan application #APP-{id} was successfully deleted.";
                }
                else
                {
                    TempData["Error"] = "Unable to delete loan application or record not found.";
                }
            }

            return RedirectToAction("Index");
        }
    }
}