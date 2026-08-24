using LoanManagement.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;

namespace LoanManagement.Controllers
{
    public class LoanApprovalController : Controller
    {
        string cs = "Data Source=DESKTOP-48DB0K2\\SQLEXPRESS;Initial Catalog=Loan;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

        public IActionResult Index()
        {
            List<LoanRecommendation> recommendations =
                new List<LoanRecommendation>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
                    SELECT
                        RecommendationId,
                        ApplicationId,
                        LoanOfficerId,
                        RecommendedLoanAmount,
                        RecommendedInterestRate,
                        RecommendedTenure,
                        OfficerRemarks,
                        RecommendationStatus,
                        RecommendationDate
                    FROM LoanRecommendations
                    WHERE RecommendationStatus = 'Submitted'
                    ORDER BY RecommendationId DESC";

                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        recommendations.Add(new LoanRecommendation
                        {
                            RecommendationId =
                                Convert.ToInt32(
                                    dr["RecommendationId"]),

                            ApplicationId =
                                Convert.ToInt32(
                                    dr["ApplicationId"]),

                            LoanOfficerId =
                                Convert.ToInt32(
                                    dr["LoanOfficerId"]),

                            RecommendedLoanAmount =
                                Convert.ToDecimal(
                                    dr["RecommendedLoanAmount"]),

                            RecommendedInterestRate =
                                Convert.ToDecimal(
                                    dr["RecommendedInterestRate"]),

                            RecommendedTenure =
                                Convert.ToInt32(
                                    dr["RecommendedTenure"]),

                            OfficerRemarks =
                                dr["OfficerRemarks"] == DBNull.Value
                                ? null
                                : dr["OfficerRemarks"].ToString(),

                            RecommendationStatus =
                                dr["RecommendationStatus"].ToString(),

                            RecommendationDate =
                                Convert.ToDateTime(
                                    dr["RecommendationDate"])
                        });
                    }
                }
            }

            return View(recommendations);
        }
        public IActionResult Details(int id)
        {
            LoanRecommendation recommendation = null;

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
                    SELECT
                        RecommendationId,
                        ApplicationId,
                        LoanOfficerId,
                        RecommendedLoanAmount,
                        RecommendedInterestRate,
                        RecommendedTenure,
                        OfficerRemarks,
                        RecommendationStatus,
                        RecommendationDate
                    FROM LoanRecommendations
                    WHERE RecommendationId = @RecommendationId";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@RecommendationId", id);

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        recommendation = new LoanRecommendation
                        {
                            RecommendationId =
                                Convert.ToInt32(
                                    dr["RecommendationId"]),

                            ApplicationId =
                                Convert.ToInt32(
                                    dr["ApplicationId"]),

                            LoanOfficerId =
                                Convert.ToInt32(
                                    dr["LoanOfficerId"]),

                            RecommendedLoanAmount =
                                Convert.ToDecimal(
                                    dr["RecommendedLoanAmount"]),

                            RecommendedInterestRate =
                                Convert.ToDecimal(
                                    dr["RecommendedInterestRate"]),

                            RecommendedTenure =
                                Convert.ToInt32(
                                    dr["RecommendedTenure"]),

                            OfficerRemarks =
                                dr["OfficerRemarks"] == DBNull.Value
                                ? null
                                : dr["OfficerRemarks"].ToString(),

                            RecommendationStatus =
                                dr["RecommendationStatus"].ToString(),

                            RecommendationDate =
                                Convert.ToDateTime(
                                    dr["RecommendationDate"])
                        };
                    }
                }
            }

            if (recommendation == null)
            {
                return NotFound();
            }

            return View(recommendation);
        }


        [HttpPost]
        public IActionResult Approve(
            int id,
            decimal approvedAmount,
            decimal interestRate,
            int tenure,
            string approvalRemarks)
        {
            int? managerId =
                HttpContext.Session.GetInt32("UserId");

            if (managerId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int applicationId = 0;

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
                    SELECT ApplicationId
                    FROM LoanRecommendations
                    WHERE RecommendationId = @RecommendationId
                    AND RecommendationStatus = 'Submitted'";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@RecommendationId", id);

                con.Open();

                object result = cmd.ExecuteScalar();

                if (result == null)
                {
                    return NotFound();
                }

                applicationId =
                    Convert.ToInt32(result);
            }

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
                    UPDATE LoanRecommendations
                    SET
                        RecommendationStatus = 'Approved',
                        ApprovedLoanAmount = @ApprovedLoanAmount,
                        ApprovedInterestRate = @ApprovedInterestRate,
                        ApprovedTenure = @ApprovedTenure,
                        ManagerId = @ManagerId,
                        ApprovalRemarks = @ApprovalRemarks,
                        ApprovalDate = GETDATE()
                    WHERE RecommendationId = @RecommendationId";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@ApprovedLoanAmount",
                    approvedAmount);

                cmd.Parameters.AddWithValue(
                    "@ApprovedInterestRate",
                    interestRate);

                cmd.Parameters.AddWithValue(
                    "@ApprovedTenure",
                    tenure);

                cmd.Parameters.AddWithValue(
                    "@ManagerId",
                    managerId.Value);

                cmd.Parameters.AddWithValue(
                    "@ApprovalRemarks",
                    (object?)approvalRemarks
                    ?? DBNull.Value);

                cmd.Parameters.AddWithValue(
                    "@RecommendationId", id);

                con.Open();

                cmd.ExecuteNonQuery();
            }

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
                    UPDATE LoanApplications
                    SET Status = 'Approved'
                    WHERE ApplicationId = @ApplicationId";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@ApplicationId",
                    applicationId);

                con.Open();

                cmd.ExecuteNonQuery();
            }


            TempData["Success"] =
                "Loan approved successfully.";

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult ModifyApprovedAmount(
            int id,
            decimal approvedAmount)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
                    UPDATE LoanRecommendations
                    SET ApprovedLoanAmount = @ApprovedLoanAmount
                    WHERE RecommendationId = @RecommendationId";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@ApprovedLoanAmount",
                    approvedAmount);
                
                cmd.Parameters.AddWithValue(
                    "@RecommendationId",
                    id);

                con.Open();

                cmd.ExecuteNonQuery();
            }

            TempData["Success"] =
                "Approved loan amount updated.";

            return RedirectToAction(
                "Details",
                new { id = id });
        }


        [HttpPost]
        public IActionResult ConfirmLoanTerms(
            int id,
            decimal interestRate,
            int tenure)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
                    UPDATE LoanRecommendations
                    SET
                        ApprovedInterestRate = @InterestRate,
                        ApprovedTenure = @Tenure
                    WHERE RecommendationId = @RecommendationId";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@InterestRate",
                    interestRate);

                cmd.Parameters.AddWithValue(
                    "@Tenure",
                    tenure);

                cmd.Parameters.AddWithValue(
                    "@RecommendationId",
                    id);

                con.Open();

                cmd.ExecuteNonQuery();
            }

            TempData["Success"] =
                "Interest rate and tenure confirmed.";

            return RedirectToAction(
                "Details",
                new { id = id });
        }



        [HttpPost]
        public IActionResult Reject(
            int id,
            string approvalRemarks)
        {
            int applicationId = 0;

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
                    SELECT ApplicationId
                    FROM LoanRecommendations
                    WHERE RecommendationId = @RecommendationId";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@RecommendationId", id);

                con.Open();

                object result = cmd.ExecuteScalar();

                if (result == null)
                {
                    return NotFound();
                }

                applicationId =
                    Convert.ToInt32(result);
            }


            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
                    UPDATE LoanRecommendations
                    SET
                        RecommendationStatus = 'Rejected',
                        ApprovalRemarks = @ApprovalRemarks,
                        ApprovalDate = GETDATE()
                    WHERE RecommendationId = @RecommendationId";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@ApprovalRemarks",
                    (object?)approvalRemarks
                    ?? DBNull.Value);

                cmd.Parameters.AddWithValue(
                    "@RecommendationId", id);

                con.Open();

                cmd.ExecuteNonQuery();
            }

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
                    UPDATE LoanApplications
                    SET Status = 'Rejected'
                    WHERE ApplicationId = @ApplicationId";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@ApplicationId",
                    applicationId);

                con.Open();

                cmd.ExecuteNonQuery();
            }


            TempData["Success"] =
                "Loan application rejected.";

            return RedirectToAction("Index");
        }
    }
}