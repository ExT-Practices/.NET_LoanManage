using LoanManagement.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;

namespace LoanManagement.Controllers
{
    public class LoanTypeController : Controller
    {
        string cs = "Data Source=DESKTOP-48DB0K2\\SQLEXPRESS;Initial Catalog=Loan;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";
     
        public IActionResult Index()
        {
            List<LoanType> loanTypes = new List<LoanType>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"SELECT LoanTypeId,
                                        LoanTypeName,
                                        InterestRate,
                                        MinAmount,
                                        MaxAmount,
                                        MaxTenure,
                                        ProcessingFee,
                                        Description,
                                        IsActive,
                                        CreatedDate
                                 FROM LoanTypes
                                 ORDER BY LoanTypeId DESC";

                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        LoanType loanType = new LoanType();

                        loanType.LoanTypeId =Convert.ToInt32(dr["LoanTypeId"]);

                        loanType.LoanTypeName =dr["LoanTypeName"].ToString();

                        loanType.InterestRate =Convert.ToDecimal(dr["InterestRate"]);

                        loanType.MinAmount =Convert.ToDecimal(dr["MinAmount"]);

                        loanType.MaxAmount =Convert.ToDecimal(dr["MaxAmount"]);

                        loanType.MaxTenure =Convert.ToInt32(dr["MaxTenure"]);

                        loanType.ProcessingFee =dr["ProcessingFee"] == DBNull.Value? null: Convert.ToDecimal(dr["ProcessingFee"]);

                        loanType.Description =dr["Description"] == DBNull.Value? null: dr["Description"].ToString();

                        loanType.IsActive =Convert.ToBoolean(dr["IsActive"]);

                        loanType.CreatedDate =Convert.ToDateTime(dr["CreatedDate"]);

                        loanTypes.Add(loanType);
                    }
                }
            }

            return View(loanTypes);
        }


        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        public IActionResult Create(LoanType loanType)
        {
            if (!ModelState.IsValid)
            {
                return View(loanType);
            }

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"INSERT INTO LoanTypes
                                (
                                    LoanTypeName,
                                    InterestRate,
                                    MinAmount,
                                    MaxAmount,
                                    MaxTenure,
                                    ProcessingFee,
                                    Description,
                                    IsActive,
                                    CreatedDate
                                )
                                VALUES
                                (
                                    @LoanTypeName,
                                    @InterestRate,
                                    @MinAmount,
                                    @MaxAmount,
                                    @MaxTenure,
                                    @ProcessingFee,
                                    @Description,
                                    @IsActive,
                                    @CreatedDate
                                )";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@LoanTypeName", loanType.LoanTypeName);

                cmd.Parameters.AddWithValue("@InterestRate", loanType.InterestRate);

                cmd.Parameters.AddWithValue("@MinAmount", loanType.MinAmount);

                cmd.Parameters.AddWithValue("@MaxAmount", loanType.MaxAmount);

                cmd.Parameters.AddWithValue("@MaxTenure", loanType.MaxTenure);

                cmd.Parameters.AddWithValue( "@ProcessingFee", (object?)loanType.ProcessingFee ?? DBNull.Value);

                cmd.Parameters.AddWithValue( "@Description", (object?)loanType.Description ?? DBNull.Value);

                cmd.Parameters.AddWithValue("@IsActive", loanType.IsActive);

                cmd.Parameters.AddWithValue("@CreatedDate", DateTime.Now);

                con.Open();

                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            LoanType loanType = null;

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"SELECT *
                                 FROM LoanTypes
                                 WHERE LoanTypeId = @LoanTypeId";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@LoanTypeId", id);

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        loanType = new LoanType
                        {
                            LoanTypeId =Convert.ToInt32(dr["LoanTypeId"]),

                            LoanTypeName = dr["LoanTypeName"].ToString(),

                            InterestRate =Convert.ToDecimal(dr["InterestRate"]),

                            MinAmount = Convert.ToDecimal(dr["MinAmount"]),

                            MaxAmount =Convert.ToDecimal(dr["MaxAmount"]),

                            MaxTenure =Convert.ToInt32(dr["MaxTenure"]),

                            ProcessingFee =dr["ProcessingFee"] == DBNull.Value? null: Convert.ToDecimal(dr["ProcessingFee"]),

                            Description =dr["Description"] == DBNull.Value? null: dr["Description"].ToString(),

                            IsActive =Convert.ToBoolean(dr["IsActive"]),

                            CreatedDate =Convert.ToDateTime(dr["CreatedDate"])
                        };
                    }
                }
            }

            if (loanType == null)
            {
                return NotFound();
            }

            return View(loanType);
        }


        [HttpPost]
        public IActionResult Edit(LoanType loanType)
        {
            if (!ModelState.IsValid)
            {
                return View(loanType);
            }

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"UPDATE LoanTypes
                                 SET LoanTypeName = @LoanTypeName,
                                     InterestRate = @InterestRate,
                                     MinAmount = @MinAmount,
                                     MaxAmount = @MaxAmount,
                                     MaxTenure = @MaxTenure,
                                     ProcessingFee = @ProcessingFee,
                                     Description = @Description,
                                     IsActive = @IsActive
                                 WHERE LoanTypeId = @LoanTypeId";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@LoanTypeId", loanType.LoanTypeId);

                cmd.Parameters.AddWithValue("@LoanTypeName", loanType.LoanTypeName);

                cmd.Parameters.AddWithValue("@InterestRate", loanType.InterestRate);

                cmd.Parameters.AddWithValue("@MinAmount", loanType.MinAmount);

                cmd.Parameters.AddWithValue("@MaxAmount", loanType.MaxAmount);

                cmd.Parameters.AddWithValue("@MaxTenure", loanType.MaxTenure);

                cmd.Parameters.AddWithValue("@ProcessingFee",(object?)loanType.ProcessingFee ?? DBNull.Value);

                cmd.Parameters.AddWithValue("@Description",(object?)loanType.Description ?? DBNull.Value);

                cmd.Parameters.AddWithValue("@IsActive", loanType.IsActive);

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
                string query ="DELETE FROM LoanTypes WHERE LoanTypeId = @LoanTypeId";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@LoanTypeId", id);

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
                string query = @"UPDATE LoanTypes
                                 SET IsActive =
                                 CASE
                                     WHEN IsActive = 1 THEN 0
                                     ELSE 1
                                 END
                                 WHERE LoanTypeId = @LoanTypeId";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@LoanTypeId", id);

                con.Open();

                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }
    }
}
