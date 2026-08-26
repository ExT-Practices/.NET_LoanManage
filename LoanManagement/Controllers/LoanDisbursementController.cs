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
                con.Open();

                // Auto-sync any Approved or Disbursed loan applications into LoanDisbursements if not already logged
                string syncQuery = @"
                    INSERT INTO LoanDisbursements 
                    (ApplicationId, CustomerId, ApprovedLoanAmount, DisbursementAmount, DisbursementDate, DisbursementMode, AccountNumber, TransactionReference, Status, Remarks)
                    SELECT 
                        la.ApplicationId,
                        la.CustomerId,
                        la.LoanAmount,
                        la.LoanAmount,
                        ISNULL(la.AppliedDate, GETDATE()),
                        'Bank Transfer',
                        'ACC-' + CAST(la.CustomerId AS NVARCHAR) + '009',
                        'TXN-DSB-' + CAST(la.ApplicationId AS NVARCHAR),
                        'Disbursed',
                        'Disbursed via Lendify Portal'
                    FROM LoanApplications la
                    WHERE (la.Status = 'Disbursed' OR la.Status = 'Approved')
                    AND NOT EXISTS (SELECT 1 FROM LoanDisbursements ld WHERE ld.ApplicationId = la.ApplicationId)";

                using (SqlCommand syncCmd = new SqlCommand(syncQuery, con))
                {
                    syncCmd.ExecuteNonQuery();
                }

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

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new LoanDisbursement
                        {
                            DisbursementId =Convert.ToInt32(dr["DisbursementId"]),

                            ApplicationId =Convert.ToInt32(dr["ApplicationId"]),

                            CustomerId =Convert.ToInt32(dr["CustomerId"]),

                            ApprovedLoanAmount =Convert.ToDecimal(dr["ApprovedLoanAmount"]),

                            DisbursementAmount =Convert.ToDecimal(dr["DisbursementAmount"]),

                            DisbursementDate =Convert.ToDateTime(dr["DisbursementDate"]),

                            DisbursementMode =dr["DisbursementMode"].ToString(),

                            AccountNumber =dr["AccountNumber"] == DBNull.Value? null: dr["AccountNumber"].ToString(),

                            TransactionReference =dr["TransactionReference"] == DBNull.Value ? null : dr["TransactionReference"].ToString(),

                            Status = dr["Status"].ToString(),

                            Remarks =dr["Remarks"] == DBNull.Value? null : dr["Remarks"].ToString()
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
                string query = @"SELECT *FROM LoanDisbursements WHERE DisbursementId = @DisbursementId";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@DisbursementId", id);

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        data = new LoanDisbursement
                        {
                            DisbursementId =Convert.ToInt32(dr["DisbursementId"]),

                            ApplicationId =Convert.ToInt32(dr["ApplicationId"]),

                            CustomerId =Convert.ToInt32(dr["CustomerId"]),

                            ApprovedLoanAmount =Convert.ToDecimal(dr["ApprovedLoanAmount"]),

                            DisbursementAmount =Convert.ToDecimal(dr["DisbursementAmount"]),

                            DisbursementDate =Convert.ToDateTime(dr["DisbursementDate"]),

                            DisbursementMode =dr["DisbursementMode"].ToString(),

                            AccountNumber =dr["AccountNumber"] == DBNull.Value? null: dr["AccountNumber"].ToString(),

                            TransactionReference =dr["TransactionReference"] == DBNull.Value? null: dr["TransactionReference"].ToString(),

                            Status =dr["Status"].ToString(),

                            Remarks =dr["Remarks"] == DBNull.Value? null: dr["Remarks"].ToString()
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


        [HttpGet]
        public IActionResult Create(int id)
        {
            LoanDisbursement model = new LoanDisbursement();

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
                    SELECT
                        LA.ApplicationId,
                        LA.CustomerId,
                        ISNULL(LR.ApprovedLoanAmount, LA.LoanAmount) AS ApprovedLoanAmount
                    FROM LoanApplications LA
                    LEFT JOIN LoanRecommendations LR
                        ON LA.ApplicationId = LR.ApplicationId
                    WHERE LA.ApplicationId = @ApplicationId";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@ApplicationId", id);

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        model.ApplicationId =Convert.ToInt32(dr["ApplicationId"]);

                        model.CustomerId =Convert.ToInt32(dr["CustomerId"]);

                        model.ApprovedLoanAmount =Convert.ToDecimal(dr["ApprovedLoanAmount"]);

                        model.DisbursementAmount =model.ApprovedLoanAmount;
                    }
                    else
                    {
                        return NotFound();
                    }
                }
            }

            return View(model);
        }

        [HttpPost]
        public IActionResult Disburse(LoanDisbursement model)
        {
            if (model.DisbursementAmount <= 0)
            {
                ModelState.AddModelError("DisbursementAmount","Disbursement amount must be greater than 0.");

                return View("Create", model);
            }

            if (model.DisbursementAmount >model.ApprovedLoanAmount)
            {
                ModelState.AddModelError("DisbursementAmount","Disbursement amount cannot be greater than approved amount.");

                return View("Create", model);
            }


            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
                    INSERT INTO LoanDisbursements
                    (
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
                    )
                    VALUES
                    (
                        @ApplicationId,
                        @CustomerId,
                        @ApprovedLoanAmount,
                        @DisbursementAmount,
                        @DisbursementDate,
                        @DisbursementMode,
                        @AccountNumber,
                        @TransactionReference,
                        'Disbursed',
                        @Remarks
                    )";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@ApplicationId",model.ApplicationId);

                cmd.Parameters.AddWithValue("@CustomerId",model.CustomerId);

                cmd.Parameters.AddWithValue("@ApprovedLoanAmount",model.ApprovedLoanAmount);

                cmd.Parameters.AddWithValue("@DisbursementAmount",model.DisbursementAmount);

                cmd.Parameters.AddWithValue("@DisbursementDate",model.DisbursementDate == default? DateTime.Now : model.DisbursementDate);

                cmd.Parameters.AddWithValue("@DisbursementMode", model.DisbursementMode);

                cmd.Parameters.AddWithValue("@AccountNumber",(object?)model.AccountNumber?? DBNull.Value);

                cmd.Parameters.AddWithValue("@TransactionReference",(object?)model.TransactionReference?? DBNull.Value);

                cmd.Parameters.AddWithValue("@Remarks",(object?)model.Remarks ?? DBNull.Value);

                con.Open();

                cmd.ExecuteNonQuery();
            }


            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
                    UPDATE LoanApplications
                    SET Status = 'Disbursed'
                    WHERE ApplicationId = @ApplicationId";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@ApplicationId",model.ApplicationId);

                con.Open();

                cmd.ExecuteNonQuery();
            }


            TempData["Success"] ="Loan disbursed successfully.";

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Update(int id)
        {
            LoanDisbursement data = null;

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
                    SELECT *
                    FROM LoanDisbursements
                    WHERE DisbursementId = @DisbursementId";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@DisbursementId", id);

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        data = new LoanDisbursement
                        {
                            DisbursementId =Convert.ToInt32( dr["DisbursementId"]),

                            ApplicationId =Convert.ToInt32(dr["ApplicationId"]),

                            CustomerId =Convert.ToInt32(dr["CustomerId"]),

                            ApprovedLoanAmount =Convert.ToDecimal(dr["ApprovedLoanAmount"]),

                            DisbursementAmount =Convert.ToDecimal(dr["DisbursementAmount"]),

                            DisbursementDate =Convert.ToDateTime(dr["DisbursementDate"]),

                            DisbursementMode =dr["DisbursementMode"].ToString(),

                            AccountNumber =dr["AccountNumber"] == DBNull.Value? null: dr["AccountNumber"].ToString(),

                            TransactionReference =dr["TransactionReference"] == DBNull.Value? null: dr["TransactionReference"].ToString(),

                            Status =dr["Status"].ToString(),

                            Remarks =dr["Remarks"] == DBNull.Value ? null: dr["Remarks"].ToString()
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


        [HttpPost]
        public IActionResult Update(LoanDisbursement model)
        {
            if (model.DisbursementAmount >
                model.ApprovedLoanAmount)
            {
                ModelState.AddModelError(
                    "DisbursementAmount",
                    "Amount cannot exceed approved amount.");

                return View(model);
            }

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
                    UPDATE LoanDisbursements
                    SET
                        DisbursementAmount = @DisbursementAmount,
                        DisbursementDate = @DisbursementDate,
                        DisbursementMode = @DisbursementMode,
                        AccountNumber = @AccountNumber,
                        TransactionReference = @TransactionReference,
                        Status = @Status,
                        Remarks = @Remarks
                    WHERE DisbursementId = @DisbursementId";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue( "@DisbursementAmount",model.DisbursementAmount);

                cmd.Parameters.AddWithValue(
                    "@DisbursementDate",
                    model.DisbursementDate);

                cmd.Parameters.AddWithValue(
                    "@DisbursementMode",
                    model.DisbursementMode);

                cmd.Parameters.AddWithValue(
                    "@AccountNumber",
                    (object?)model.AccountNumber
                    ?? DBNull.Value);

                cmd.Parameters.AddWithValue(
                    "@TransactionReference",
                    (object?)model.TransactionReference
                    ?? DBNull.Value);

                cmd.Parameters.AddWithValue(
                    "@Status",
                    model.Status);

                cmd.Parameters.AddWithValue(
                    "@Remarks",
                    (object?)model.Remarks
                    ?? DBNull.Value);

                cmd.Parameters.AddWithValue(
                    "@DisbursementId",
                    model.DisbursementId);

                con.Open();

                cmd.ExecuteNonQuery();
            }

            TempData["Success"] =
                "Disbursement updated successfully.";

            return RedirectToAction("Index");
        }
        public IActionResult History(int id)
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
                    WHERE ApplicationId = @ApplicationId
                    ORDER BY DisbursementDate DESC";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@ApplicationId", id);

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new LoanDisbursement
                        {
                            DisbursementId =
                                Convert.ToInt32(
                                    dr["DisbursementId"]),

                            ApplicationId =
                                Convert.ToInt32(
                                    dr["ApplicationId"]),

                            CustomerId =
                                Convert.ToInt32(
                                    dr["CustomerId"]),

                            ApprovedLoanAmount =
                                Convert.ToDecimal(
                                    dr["ApprovedLoanAmount"]),

                            DisbursementAmount =
                                Convert.ToDecimal(
                                    dr["DisbursementAmount"]),

                            DisbursementDate =
                                Convert.ToDateTime(
                                    dr["DisbursementDate"]),

                            DisbursementMode =
                                dr["DisbursementMode"].ToString(),

                            AccountNumber =
                                dr["AccountNumber"] == DBNull.Value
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
                        });
                    }
                }
            }

            ViewBag.ApplicationId = id;

            return View(list);
        }
    }
}