using LoanManagement.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;

namespace LoanManagement.Controllers
{
    public class LoanApplicationController : Controller
    {
        string cs = "Data Source=DESKTOP-48DB0K2\\SQLEXPRESS;Initial Catalog=Loan;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

        private void LoadDropdown()
        {
            List<Customer> customers = new List<Customer>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"SELECT CustomerId, FullName
                                 FROM Customers
                                 WHERE IsActive = 1
                                 ORDER BY FullName";

                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        customers.Add(new Customer
                        {
                            CustomerId = Convert.ToInt32(dr["CustomerId"]),
                            FullName = dr["FullName"].ToString()
                        });
                    }
                }
            }

            ViewBag.Customers = customers;


            List<LoanType> loanTypes = new List<LoanType>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"SELECT LoanTypeId, LoanTypeName
                                 FROM LoanTypes
                                 WHERE IsActive = 1
                                 ORDER BY LoanTypeName";

                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        loanTypes.Add(new LoanType
                        {
                            LoanTypeId = Convert.ToInt32(dr["LoanTypeId"]),
                            LoanTypeName = dr["LoanTypeName"].ToString()
                        });
                    }
                }
            }

            ViewBag.LoanTypes = loanTypes;
        }


        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Create()
        {
            LoadDropdown();

            return View();
        }


        [HttpPost]
        public IActionResult Create(LoanApplication application)
        {
            if (!ModelState.IsValid)
            {
                LoadDropdown();

                return View(application);
            }

            using (SqlConnection con = new SqlConnection(cs))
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
                                    @Status,
                                    @AppliedDate
                                )";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@CustomerId", application.CustomerId);

                cmd.Parameters.AddWithValue(
                    "@LoanTypeId", application.LoanTypeId);

                cmd.Parameters.AddWithValue(
                    "@LoanAmount", application.LoanAmount);

                cmd.Parameters.AddWithValue(
                    "@Tenure", application.Tenure);

                cmd.Parameters.AddWithValue(
                    "@InterestRate", application.InterestRate);

                cmd.Parameters.AddWithValue(
                    "@Purpose",
                    (object?)application.Purpose ?? DBNull.Value);

                cmd.Parameters.AddWithValue(
                    "@Status", "Pending");

                cmd.Parameters.AddWithValue(
                    "@AppliedDate", DateTime.Now);

                con.Open();

                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }
    }
}