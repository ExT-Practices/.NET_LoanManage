using LoanManagement.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;

namespace LoanManagement.Controllers
{
    public class LoanDisbursementController : Controller
    {
        string cs = "Data Source=DESKTOP-48DB0K2\\SQLEXPRESS;Initial Catalog=Loan;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";
        public IActionResult Index()
        {
            List<LoanDisbursement> list =
                new List<LoanDisbursement>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
                    SELECT
                        DisbursementId,
                        ApplicationId,
                        CustomerId,
                        ApprovedLoanAmount,
                        DisbursementAmount,
                        DisbursementDate,
                        DisbursementMode,
                        AccountNumber,
                        TransactionReference,
                        Status,
                        Remarks
                    FROM LoanDisbursements
                    ORDER BY DisbursementId DESC";

                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new LoanDisbursement
                        {
                            DisbursementId =Convert.ToInt32(dr["DisbursementId"]),

                            ApplicationId = Convert.ToInt32(dr["ApplicationId"]),

                            CustomerId =Convert.ToInt32(dr["CustomerId"]),

                            ApprovedLoanAmount =Convert.ToDecimal(dr["ApprovedLoanAmount"]),

                            DisbursementAmount =Convert.ToDecimal(dr["DisbursementAmount"]),

                            DisbursementDate =Convert.ToDateTime(dr["DisbursementDate"]),

                            DisbursementMode = dr["DisbursementMode"].ToString(),

                            AccountNumber = dr["AccountNumber"] == DBNull.Value ? null: dr["AccountNumber"].ToString(),

                            TransactionReference =dr["TransactionReference"] == DBNull.Value? null: dr["TransactionReference"].ToString(),

                            Status =dr["Status"].ToString(),

                            Remarks =dr["Remarks"] == DBNull.Value? null: dr["Remarks"].ToString()
                        });
                    }
                }
            }

            return View(list);
        }

        public IActionResult Details(int id)
        {
            LoanDisbursement data = null;

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
                    SELECT *
                    FROM LoanDisbursements
                    WHERE DisbursementId = @DisbursementId";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@DisbursementId", id);

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        data = new LoanDisbursement
                        {
                            DisbursementId =Convert.ToInt32(dr["DisbursementId"]),

                            ApplicationId =Convert.ToInt32(dr["ApplicationId"]),

                            CustomerId = Convert.ToInt32(dr["CustomerId"]),

                            ApprovedLoanAmount =Convert.ToDecimal(dr["ApprovedLoanAmount"]),

                            DisbursementAmount =Convert.ToDecimal(dr["DisbursementAmount"]),

                            DisbursementDate =Convert.ToDateTime( dr["DisbursementDate"]),

                            DisbursementMode = dr["DisbursementMode"].ToString(),

                            AccountNumber =dr["AccountNumber"] == DBNull.Value
                                ? null
                                : dr["AccountNumber"].ToString(),

                            TransactionReference =
                                dr["TransactionReference"] == DBNull.Value
                                ? null
                                : dr["TransactionReference"].ToString(),

                            Status =
                                dr["Status"].ToString(),

                            Remarks =
                                dr["Remarks"] == DBNull.Value
                                ? null
                                : dr["Remarks"].ToString()
                        };
                    }
                }
            }

            if (data == null)
            {
                return NotFound();
            }

            return View(data);
        }
    }
}
