using LoanManagement.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;

namespace LoanManagement.Controllers
{
    public class LoanRecommendationController : Controller
    {
        string cs = "Data Source=DESKTOP-48DB0K2\\SQLEXPRESS;Initial Catalog=Loan;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

        [HttpGet]
        public IActionResult Create(int applicationId)
        {
            int? userId =
                HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            ViewBag.ApplicationId = applicationId;

            return View();
        }

        [HttpPost]
        public IActionResult Submit(LoanRecommendation model)
        {
            int? userId =
                HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }


            bool applicationExists = false;

            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                string query = @"SELECT COUNT(*)FROM LoanApplications WHERE ApplicationId = @ApplicationId";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@ApplicationId",model.ApplicationId);

                con.Open();

                int count = Convert.ToInt32(cmd.ExecuteScalar());

                applicationExists = count > 0;
            }


            if (!applicationExists)
            {
                return NotFound();
            }


            using (SqlConnection con =new SqlConnection(cs))
            {
                string query = @"
                    INSERT INTO LoanRecommendations
                    (
                        ApplicationId,
                        LoanOfficerId,
                        RecommendedLoanAmount,
                        RecommendedInterestRate,
                        RecommendedTenure,
                        OfficerRemarks,
                        RecommendationStatus,
                        RecommendationDate
                    )
                    VALUES
                    (
                        @ApplicationId,
                        @LoanOfficerId,
                        @RecommendedLoanAmount,
                        @RecommendedInterestRate,
                        @RecommendedTenure,
                        @OfficerRemarks,
                        'Submitted',
                        GETDATE()
                    )";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@ApplicationId",model.ApplicationId);

                cmd.Parameters.AddWithValue("@LoanOfficerId",userId.Value);

                cmd.Parameters.AddWithValue("@RecommendedLoanAmount",model.RecommendedLoanAmount);

                cmd.Parameters.AddWithValue("@RecommendedInterestRate",model.RecommendedInterestRate);

                cmd.Parameters.AddWithValue("@RecommendedTenure", model.RecommendedTenure);

                cmd.Parameters.AddWithValue("@OfficerRemarks",(object?)model.OfficerRemarks?? DBNull.Value);

                con.Open();

                cmd.ExecuteNonQuery();
            }


            using (SqlConnection con =new SqlConnection(cs))
            {
                string query = @"UPDATE LoanApplications SET Status = 'Recommended' WHERE ApplicationId = @ApplicationId";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@ApplicationId",model.ApplicationId);

                con.Open();
                                    
                cmd.ExecuteNonQuery();
            }


            TempData["Success"] ="Loan recommendation submitted successfully.";

            return RedirectToAction("Index","LoanVerification");
        }
    }
}