using LoanManagement.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;

namespace LoanManagement.Controllers
{
    public class CustomerController : Controller
    {
        string cs = "Data Source=DESKTOP-48DB0K2\\SQLEXPRESS;Initial Catalog=Loan;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";


        private void LoadDropdown()
        {
            List<User> users = new List<User>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"SELECT UserId, FullName
                                 FROM Users
                                 WHERE Role = 'Customer'
                                 AND IsActive = 1
                                 ORDER BY FullName";

                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        users.Add(new User
                        {
                            UserId = Convert.ToInt32(dr["UserId"]),
                            FullName = dr["FullName"].ToString()
                        });
                    }
                }
            }

            ViewBag.Users = users;
        }

        public IActionResult Index()
        {
            List<Customer> customers = new List<Customer>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"SELECT CustomerId, UserId, FullName,
                                Email, PhoneNumber, Address, City,
                                State, IsActive, CreatedDate
                                FROM Customers
                                ORDER BY CustomerId DESC";

                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    Customer customer = new Customer();

                    customer.CustomerId = Convert.ToInt32(dr["CustomerId"]);
                    customer.UserId = Convert.ToInt32(dr["UserId"]);
                    customer.FullName = dr["FullName"].ToString();
                    customer.Email = dr["Email"].ToString();

                    customer.PhoneNumber =
                        dr["PhoneNumber"] == DBNull.Value
                        ? null
                        : dr["PhoneNumber"].ToString();

                    customer.Address =
                        dr["Address"] == DBNull.Value
                        ? null
                        : dr["Address"].ToString();

                    customer.City =
                        dr["City"] == DBNull.Value
                        ? null
                        : dr["City"].ToString();

                    customer.State =
                        dr["State"] == DBNull.Value
                        ? null
                        : dr["State"].ToString();

                    customer.IsActive =
                        Convert.ToBoolean(dr["IsActive"]);

                    customer.CreatedDate =
                        Convert.ToDateTime(dr["CreatedDate"]);

                    customers.Add(customer);
                }

                dr.Close();
            }

            return View(customers);
        }


        [HttpGet]
        public IActionResult Create()
        {

            LoadDropdown();
            return View();
        }


        [HttpPost]
        public IActionResult Create(Customer customer)
        {
            if (!ModelState.IsValid)
            {
                LoadDropdown();

                return View(customer);
            }

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"INSERT INTO Customers
                                (UserId, FullName, Email, PhoneNumber,
                                 Address, City, State, IsActive, CreatedDate)
                                VALUES
                                (@UserId, @FullName, @Email, @PhoneNumber,
                                 @Address, @City, @State, @IsActive, @CreatedDate)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@UserId", customer.UserId);
                cmd.Parameters.AddWithValue("@FullName", customer.FullName);
                cmd.Parameters.AddWithValue("@Email", customer.Email);
                cmd.Parameters.AddWithValue("@PhoneNumber",
                    (object?)customer.PhoneNumber ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Address",
                    (object?)customer.Address ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@City",
                    (object?)customer.City ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@State",
                    (object?)customer.State ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@IsActive", customer.IsActive);
                cmd.Parameters.AddWithValue("@CreatedDate", DateTime.Now);

                con.Open();

                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query =
                    "DELETE FROM Customers WHERE CustomerId = @CustomerId";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@CustomerId", id);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }


        [HttpPost]
        public IActionResult ToggleStatus(int id)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"UPDATE Customers
                                SET IsActive =
                                CASE
                                    WHEN IsActive = 1 THEN 0
                                    ELSE 1
                                END
                                WHERE CustomerId = @CustomerId";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@CustomerId", id);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }
     

        [HttpGet]
        public IActionResult Edit(int id)
        {
            Customer customer = null;

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"SELECT CustomerId, UserId, FullName, Email,
                         PhoneNumber, Address, City, State,
                         IsActive, CreatedDate
                         FROM Customers
                         WHERE CustomerId = @CustomerId";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerId", id);

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        customer = new Customer
                        {
                            CustomerId = Convert.ToInt32(dr["CustomerId"]),
                            UserId = Convert.ToInt32(dr["UserId"]),
                            FullName = dr["FullName"].ToString(),
                            Email = dr["Email"].ToString(),

                            PhoneNumber = dr["PhoneNumber"] == DBNull.Value
                                ? null
                                : dr["PhoneNumber"].ToString(),

                            Address = dr["Address"] == DBNull.Value
                                ? null
                                : dr["Address"].ToString(),

                            City = dr["City"] == DBNull.Value
                                ? null
                                : dr["City"].ToString(),

                            State = dr["State"] == DBNull.Value
                                ? null
                                : dr["State"].ToString(),

                            IsActive = Convert.ToBoolean(dr["IsActive"]),
                            CreatedDate = Convert.ToDateTime(dr["CreatedDate"])
                        };
                    }
                }
            }

            if (customer == null)
            {
                return NotFound();
            }

            LoadDropdown();

            return View(customer);
        }


        [HttpPost]
        public IActionResult Edit(Customer customer)
        {
            if (!ModelState.IsValid)
            {
                LoadDropdown();
                return View(customer);
            }

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"UPDATE Customers
                         SET UserId = @UserId,
                             FullName = @FullName,
                             Email = @Email,
                             PhoneNumber = @PhoneNumber,
                             Address = @Address,
                             City = @City,
                             State = @State,
                             IsActive = @IsActive
                         WHERE CustomerId = @CustomerId";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@CustomerId", customer.CustomerId);
                cmd.Parameters.AddWithValue("@UserId", customer.UserId);
                cmd.Parameters.AddWithValue("@FullName", customer.FullName);
                cmd.Parameters.AddWithValue("@Email", customer.Email);

                cmd.Parameters.AddWithValue(
                    "@PhoneNumber",
                    (object?)customer.PhoneNumber ?? DBNull.Value
                );

                cmd.Parameters.AddWithValue(
                    "@Address",
                    (object?)customer.Address ?? DBNull.Value
                );

                cmd.Parameters.AddWithValue(
                    "@City",
                    (object?)customer.City ?? DBNull.Value
                );

                cmd.Parameters.AddWithValue(
                    "@State",
                    (object?)customer.State ?? DBNull.Value
                );

                cmd.Parameters.AddWithValue("@IsActive", customer.IsActive);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Search(string search)
        {
            List<Customer> customers = new List<Customer>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"SELECT CustomerId, UserId, FullName,
                                Email, PhoneNumber, Address, City,
                                State, IsActive, CreatedDate
                                FROM Customers
                                WHERE FullName LIKE @Search
                                OR Email LIKE @Search
                                OR PhoneNumber LIKE @Search
                                ORDER BY CustomerId DESC";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@Search",
                    "%" + search + "%"
                );

                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    Customer customer = new Customer
                    {
                        CustomerId = Convert.ToInt32(dr["CustomerId"]),
                        UserId = Convert.ToInt32(dr["UserId"]),
                        FullName = dr["FullName"].ToString(),
                        Email = dr["Email"].ToString(),

                        PhoneNumber = dr["PhoneNumber"] == DBNull.Value
                            ? null
                            : dr["PhoneNumber"].ToString(),

                        Address = dr["Address"] == DBNull.Value
                            ? null
                            : dr["Address"].ToString(),

                        City = dr["City"] == DBNull.Value
                            ? null
                            : dr["City"].ToString(),

                        State = dr["State"] == DBNull.Value
                            ? null
                            : dr["State"].ToString(),

                        IsActive = Convert.ToBoolean(dr["IsActive"]),
                        CreatedDate = Convert.ToDateTime(dr["CreatedDate"])
                    };

                    customers.Add(customer);
                }

                dr.Close();
            }

            return View("Index", customers);
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            Customer customer = null;

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"SELECT CustomerId, UserId, FullName,
                                Email, PhoneNumber, Address, City,
                                State, IsActive, CreatedDate
                                FROM Customers
                                WHERE CustomerId = @CustomerId";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@CustomerId", id);

                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    customer = new Customer
                    {
                        CustomerId = Convert.ToInt32(dr["CustomerId"]),
                        UserId = Convert.ToInt32(dr["UserId"]),
                        FullName = dr["FullName"].ToString(),
                        Email = dr["Email"].ToString(),

                        PhoneNumber = dr["PhoneNumber"] == DBNull.Value
                            ? null
                            : dr["PhoneNumber"].ToString(),

                        Address = dr["Address"] == DBNull.Value
                            ? null
                            : dr["Address"].ToString(),

                        City = dr["City"] == DBNull.Value
                            ? null
                            : dr["City"].ToString(),

                        State = dr["State"] == DBNull.Value
                            ? null
                            : dr["State"].ToString(),

                        IsActive = Convert.ToBoolean(dr["IsActive"]),
                        CreatedDate = Convert.ToDateTime(dr["CreatedDate"])
                    };
                }

                dr.Close();
            }

            if (customer == null)
            {
                return NotFound();
            }

            return View(customer);
        }
    }
}
