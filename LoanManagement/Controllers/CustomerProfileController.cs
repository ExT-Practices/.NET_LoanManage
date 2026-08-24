using LoanManagement.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;

namespace LoanManagement.Controllers
{
    public class CustomerProfileController : Controller
    {
        string cs = "Data Source=DESKTOP-48DB0K2\\SQLEXPRESS;Initial Catalog=Loan;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

        public IActionResult Index()
        {
            int? customerId =
                HttpContext.Session.GetInt32("CustomerId");

            if (customerId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            Customer customer = null;

            using (SqlConnection con = new SqlConnection(cs))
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

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@CustomerId",
                    customerId.Value);

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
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

        [HttpGet]
        public IActionResult Edit()
        {
            int? customerId =
                HttpContext.Session.GetInt32("CustomerId");

            if (customerId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            Customer customer = null;

            using (SqlConnection con = new SqlConnection(cs))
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

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@CustomerId",
                    customerId.Value);

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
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



        [HttpPost]
        public IActionResult Update(Customer model)
        {
            int? customerId =
                HttpContext.Session.GetInt32("CustomerId");

            if (customerId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
                    UPDATE Customers
                    SET
                        FullName = @FullName,
                        PhoneNumber = @PhoneNumber,
                        Address = @Address
                    WHERE CustomerId = @CustomerId";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@CustomerId",
                    customerId.Value);

                cmd.Parameters.AddWithValue(
                    "@FullName",
                    model.FullName);

                cmd.Parameters.AddWithValue(
                    "@PhoneNumber",
                    model.PhoneNumber);

                cmd.Parameters.AddWithValue(
                    "@Address",
                    (object?)model.Address ?? DBNull.Value);

                con.Open();

                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }
    }
}