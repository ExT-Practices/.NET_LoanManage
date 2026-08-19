using LoanManagement.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;

namespace LoanManagement.Controllers
{
    public class LoanConfigurationController : Controller
    {
        string cs = "Data Source=DESKTOP-48DB0K2\\SQLEXPRESS;Initial Catalog=Loan;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";


        private void LoadDropdown()
        {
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
            List<LoanConfiguration> configurations =
                new List<LoanConfiguration>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"SELECT 
                                    lc.ConfigurationId,
                                    lc.LoanTypeId,
                                    lt.LoanTypeName,
                                    lc.InterestRate,
                                    lc.MinTenure,
                                    lc.MaxTenure,
                                    lc.ProcessingFee,
                                    lc.LatePaymentCharge,
                                    lc.IsActive,
                                    lc.CreatedDate
                                 FROM LoanConfigurations lc
                                 INNER JOIN LoanTypes lt
                                 ON lc.LoanTypeId = lt.LoanTypeId
                                 ORDER BY lc.ConfigurationId DESC";

                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        LoanConfiguration config =
                            new LoanConfiguration();

                        config.ConfigurationId =
                            Convert.ToInt32(dr["ConfigurationId"]);

                        config.LoanTypeId =
                            Convert.ToInt32(dr["LoanTypeId"]);

                        config.InterestRate =
                            Convert.ToDecimal(dr["InterestRate"]);

                        config.MinTenure =
                            Convert.ToInt32(dr["MinTenure"]);

                        config.MaxTenure =
                            Convert.ToInt32(dr["MaxTenure"]);

                        config.ProcessingFee =
                            dr["ProcessingFee"] == DBNull.Value
                            ? null
                            : Convert.ToDecimal(dr["ProcessingFee"]);

                        config.LatePaymentCharge =
                            dr["LatePaymentCharge"] == DBNull.Value
                            ? null
                            : Convert.ToDecimal(
                                dr["LatePaymentCharge"]);

                        config.IsActive =
                            Convert.ToBoolean(dr["IsActive"]);

                        config.CreatedDate =
                            Convert.ToDateTime(dr["CreatedDate"]);

                        configurations.Add(config);
                    }
                }
            }

            return View(configurations);
        }

        [HttpGet]
        public IActionResult Create()
        {
            LoadDropdown();

            return View();
        }


        [HttpPost]
        public IActionResult Create(LoanConfiguration config)
        {
            if (!ModelState.IsValid)
            {
                LoadDropdown();
                return View(config);
            }

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"INSERT INTO LoanConfigurations
                                (
                                    LoanTypeId,
                                    InterestRate,
                                    MinTenure,
                                    MaxTenure,
                                    ProcessingFee,
                                    LatePaymentCharge,
                                    IsActive,
                                    CreatedDate
                                )
                                VALUES
                                (
                                    @LoanTypeId,
                                    @InterestRate,
                                    @MinTenure,
                                    @MaxTenure,
                                    @ProcessingFee,
                                    @LatePaymentCharge,
                                    @IsActive,
                                    @CreatedDate
                                )";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@LoanTypeId", config.LoanTypeId);

                cmd.Parameters.AddWithValue(
                    "@InterestRate", config.InterestRate);

                cmd.Parameters.AddWithValue(
                    "@MinTenure", config.MinTenure);

                cmd.Parameters.AddWithValue(
                    "@MaxTenure", config.MaxTenure);

                cmd.Parameters.AddWithValue(
                    "@ProcessingFee",
                    (object?)config.ProcessingFee ?? DBNull.Value);

                cmd.Parameters.AddWithValue(
                    "@LatePaymentCharge",
                    (object?)config.LatePaymentCharge ?? DBNull.Value);

                cmd.Parameters.AddWithValue(
                    "@IsActive", config.IsActive);

                cmd.Parameters.AddWithValue(
                    "@CreatedDate", DateTime.Now);

                con.Open();

                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            LoanConfiguration config = null;

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"SELECT *
                                 FROM LoanConfigurations
                                 WHERE ConfigurationId =
                                 @ConfigurationId";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@ConfigurationId", id);

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        config = new LoanConfiguration
                        {
                            ConfigurationId =
                                Convert.ToInt32(
                                    dr["ConfigurationId"]),

                            LoanTypeId =
                                Convert.ToInt32(
                                    dr["LoanTypeId"]),

                            InterestRate =
                                Convert.ToDecimal(
                                    dr["InterestRate"]),

                            MinTenure =
                                Convert.ToInt32(
                                    dr["MinTenure"]),

                            MaxTenure =
                                Convert.ToInt32(
                                    dr["MaxTenure"]),

                            ProcessingFee =
                                dr["ProcessingFee"] == DBNull.Value
                                ? null
                                : Convert.ToDecimal(
                                    dr["ProcessingFee"]),

                            LatePaymentCharge =
                                dr["LatePaymentCharge"] == DBNull.Value
                                ? null
                                : Convert.ToDecimal(
                                    dr["LatePaymentCharge"]),

                            IsActive =
                                Convert.ToBoolean(
                                    dr["IsActive"]),

                            CreatedDate =
                                Convert.ToDateTime(
                                    dr["CreatedDate"])
                        };
                    }
                }
            }

            if (config == null)
            {
                return NotFound();
            }

            LoadDropdown();

            return View(config);
        }


        [HttpPost]
        public IActionResult Edit(LoanConfiguration config)
        {
            if (!ModelState.IsValid)
            {
                LoadDropdown();
                return View(config);
            }

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"UPDATE LoanConfigurations
                                 SET LoanTypeId = @LoanTypeId,
                                     InterestRate = @InterestRate,
                                     MinTenure = @MinTenure,
                                     MaxTenure = @MaxTenure,
                                     ProcessingFee = @ProcessingFee,
                                     LatePaymentCharge =
                                         @LatePaymentCharge,
                                     IsActive = @IsActive
                                 WHERE ConfigurationId =
                                     @ConfigurationId";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@ConfigurationId",
                    config.ConfigurationId);

                cmd.Parameters.AddWithValue(
                    "@LoanTypeId",
                    config.LoanTypeId);

                cmd.Parameters.AddWithValue(
                    "@InterestRate",
                    config.InterestRate);

                cmd.Parameters.AddWithValue(
                    "@MinTenure",
                    config.MinTenure);

                cmd.Parameters.AddWithValue(
                    "@MaxTenure",
                    config.MaxTenure);

                cmd.Parameters.AddWithValue(
                    "@ProcessingFee",
                    (object?)config.ProcessingFee
                    ?? DBNull.Value);

                cmd.Parameters.AddWithValue(
                    "@LatePaymentCharge",
                    (object?)config.LatePaymentCharge
                    ?? DBNull.Value);

                cmd.Parameters.AddWithValue(
                    "@IsActive",
                    config.IsActive);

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
                    @"DELETE FROM LoanConfigurations
                      WHERE ConfigurationId = @ConfigurationId";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@ConfigurationId", id);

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
                string query = @"UPDATE LoanConfigurations
                                 SET IsActive =
                                 CASE
                                     WHEN IsActive = 1 THEN 0
                                     ELSE 1
                                 END
                                 WHERE ConfigurationId =
                                     @ConfigurationId";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@ConfigurationId", id);

                con.Open();

                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }
    }
}
