using LoanManagement.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;

namespace LoanManagement.Controllers
{
    public class EMIController : Controller
    {
        string cs = "Data Source=DESKTOP-48DB0K2\\SQLEXPRESS;Initial Catalog=Loan;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";


        public IActionResult Index(int applicationId)
        {
            List<EMISchedule> list = new List<EMISchedule>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
                    SELECT
                        EMIId,
                        ApplicationId,
                        CustomerId,
                        EMINumber,
                        DueDate,
                        EMIAmount,
                        PrincipalAmount,
                        InterestAmount,
                        PaidAmount,
                        RemainingAmount,
                        PaymentDate,
                        Status,
                        Remarks
                    FROM EMISchedules
                    WHERE (@ApplicationId = 0 OR ApplicationId = @ApplicationId)
                    ORDER BY ApplicationId, EMINumber";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@ApplicationId",
                    applicationId);

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(MapEMI(dr));
                    }
                }
            }

            ViewBag.ApplicationId = applicationId;

            return View(list);
        }


        // =====================================================
        // 2. GENERATE EMI - GET
        // =====================================================

        [HttpGet]
        public IActionResult Generate(int applicationId)
        {
            GenerateEMIViewModel model =
                new GenerateEMIViewModel();

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
                    SELECT
                        ApplicationId,
                        CustomerId,
                        LoanAmount AS ApprovedLoanAmount,
                        InterestRate,
                        Tenure
                    FROM LoanApplications
                    WHERE ApplicationId = @ApplicationId";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@ApplicationId",
                    applicationId);

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        model.ApplicationId =
                            Convert.ToInt32(
                                dr["ApplicationId"]);

                        model.CustomerId =
                            Convert.ToInt32(
                                dr["CustomerId"]);

                        model.LoanAmount =
                            Convert.ToDecimal(
                                dr["ApprovedLoanAmount"]);

                        model.InterestRate =
                            Convert.ToDecimal(
                                dr["InterestRate"]);

                        model.Tenure =
                            Convert.ToInt32(
                                dr["Tenure"]);
                    }
                    else
                    {
                        if (applicationId == 0)
                        {
                            return View(model);
                        }

                        TempData["Error"] =
                            "Loan application #" + applicationId + " not found.";

                        return RedirectToAction("Index");
                    }
                }
            }

            model.FirstDueDate =
                DateTime.Today.AddMonths(1);

            return View(model);
        }


     

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Generate(
            GenerateEMIViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (model.LoanAmount <= 0)
            {
                ModelState.AddModelError(
                    "LoanAmount",
                    "Loan amount must be greater than 0.");

                return View(model);
            }

            if (model.InterestRate < 0)
            {
                ModelState.AddModelError(
                    "InterestRate",
                    "Interest rate cannot be negative.");

                return View(model);
            }

            if (model.Tenure <= 0)
            {
                ModelState.AddModelError(
                    "Tenure",
                    "Tenure must be greater than 0.");

                return View(model);
            }


            using (SqlConnection con = new SqlConnection(cs))
            {
                string checkQuery = @"
                    SELECT COUNT(*)
                    FROM EMISchedules
                    WHERE ApplicationId = @ApplicationId";

                SqlCommand checkCmd =
                    new SqlCommand(checkQuery, con);

                checkCmd.Parameters.AddWithValue(
                    "@ApplicationId",
                    model.ApplicationId);

                con.Open();

                int count =
                    Convert.ToInt32(
                        checkCmd.ExecuteScalar());

                if (count > 0)
                {
                    TempData["Error"] =
                        "EMI schedule already exists.";

                    return RedirectToAction(
                        "Index",
                        new
                        {
                            applicationId =
                                model.ApplicationId
                        });
                }
            }


         

            decimal monthlyRate =
                model.InterestRate / 12 / 100;

            decimal emi;

            if (monthlyRate == 0)
            {
                emi =
                    model.LoanAmount /
                    model.Tenure;
            }
            else
            {
                double principal =
                    (double)model.LoanAmount;

                double rate =
                    (double)monthlyRate;

                int months =
                    model.Tenure;

                emi = (decimal)
                    (
                        principal *
                        rate *
                        Math.Pow(1 + rate, months)
                        /
                        (
                            Math.Pow(
                                1 + rate,
                                months) - 1
                        )
                    );
            }


            decimal remainingPrincipal =
                model.LoanAmount;


            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                con.Open();

                SqlTransaction transaction =
                    con.BeginTransaction();

                try
                {
                    for (int i = 1;
                         i <= model.Tenure;
                         i++)
                    {
                        decimal interestAmount =
                            remainingPrincipal *
                            monthlyRate;

                        decimal principalAmount =
                            emi -
                            interestAmount;

                        decimal currentEMI =
                            emi;

                        if (i == model.Tenure)
                        {
                            principalAmount =
                                remainingPrincipal;

                            currentEMI =
                                principalAmount +
                                interestAmount;
                        }


                        decimal remainingAmount =
                            remainingPrincipal -
                            principalAmount;

                        if (remainingAmount < 0)
                        {
                            remainingAmount = 0;
                        }


                        DateTime dueDate =
                            model.FirstDueDate
                            .AddMonths(i - 1);


                        string insertQuery = @"
                            INSERT INTO EMISchedules
                            (
                                ApplicationId,
                                CustomerId,
                                EMINumber,
                                DueDate,
                                EMIAmount,
                                PrincipalAmount,
                                InterestAmount,
                                PaidAmount,
                                RemainingAmount,
                                Status
                            )
                            VALUES
                            (
                                @ApplicationId,
                                @CustomerId,
                                @EMINumber,
                                @DueDate,
                                @EMIAmount,
                                @PrincipalAmount,
                                @InterestAmount,
                                0,
                                @RemainingAmount,
                                'Pending'
                            )";


                        SqlCommand cmd =
                            new SqlCommand(
                                insertQuery,
                                con,
                                transaction);


                        cmd.Parameters.AddWithValue(
                            "@ApplicationId",
                            model.ApplicationId);

                        cmd.Parameters.AddWithValue(
                            "@CustomerId",
                            model.CustomerId);

                        cmd.Parameters.AddWithValue(
                            "@EMINumber",
                            i);

                        cmd.Parameters.AddWithValue(
                            "@DueDate",
                            dueDate);

                        cmd.Parameters.AddWithValue(
                            "@EMIAmount",
                            Math.Round(
                                currentEMI,
                                2));

                        cmd.Parameters.AddWithValue(
                            "@PrincipalAmount",
                            Math.Round(
                                principalAmount,
                                2));

                        cmd.Parameters.AddWithValue(
                            "@InterestAmount",
                            Math.Round(
                                interestAmount,
                                2));

                        cmd.Parameters.AddWithValue(
                            "@RemainingAmount",
                            Math.Round(
                                remainingAmount,
                                2));

                        cmd.ExecuteNonQuery();


                        remainingPrincipal =
                            remainingAmount;
                    }

                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }


            TempData["Success"] =
                "EMI schedule generated successfully.";

            return RedirectToAction(
                "Index",
                new
                {
                    applicationId =
                        model.ApplicationId
                });
        }


        // =====================================================
        // 4. EMI DETAILS
        // =====================================================

        public IActionResult Details(int id)
        {
            EMISchedule? emi = null;

            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                string query = @"
                    SELECT *
                    FROM EMISchedules
                    WHERE EMIId = @EMIId";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@EMIId",
                    id);

                con.Open();

                using (SqlDataReader dr =
                       cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        emi = MapEMI(dr);
                    }
                }
            }

            if (emi == null)
            {
                return NotFound();
            }

            return View(emi);
        }


        // =====================================================
        // 5. UPDATE EMI RECORD
        // =====================================================

        [HttpGet]
        public IActionResult Edit(int id)
        {
            EMISchedule? emi = GetEMI(id);

            if (emi == null)
            {
                return NotFound();
            }

            return View(emi);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(EMISchedule model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                string query = @"
                    UPDATE EMISchedules
                    SET
                        PaidAmount = @PaidAmount,
                        RemainingAmount = @RemainingAmount,
                        PaymentDate = @PaymentDate,
                        Status = @Status,
                        Remarks = @Remarks
                    WHERE EMIId = @EMIId";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@PaidAmount",
                    model.PaidAmount);

                cmd.Parameters.AddWithValue(
                    "@RemainingAmount",
                    model.RemainingAmount);

                cmd.Parameters.AddWithValue(
                    "@PaymentDate",
                    (object?)model.PaymentDate ??
                    DBNull.Value);

                cmd.Parameters.AddWithValue(
                    "@Status",
                    model.Status);

                cmd.Parameters.AddWithValue(
                    "@Remarks",
                    (object?)model.Remarks ??
                    DBNull.Value);

                cmd.Parameters.AddWithValue(
                    "@EMIId",
                    model.EMIId);

                con.Open();

                cmd.ExecuteNonQuery();
            }

            TempData["Success"] =
                "EMI record updated successfully.";

            return RedirectToAction(
                "Details",
                new { id = model.EMIId });
        }


        // =====================================================
        // 6. PENDING EMI
        // =====================================================

        public IActionResult Pending()
        {
            List<EMISchedule> list =
                GetByStatus("Pending");

            return View(list);
        }


        // =====================================================
        // 7. PAID EMI
        // =====================================================

        public IActionResult Paid()
        {
            List<EMISchedule> list =
                GetByStatus("Paid");

            return View(list);
        }


        // =====================================================
        // 8. OVERDUE EMI
        // =====================================================

        public IActionResult Overdue()
        {
            List<EMISchedule> list =
                new List<EMISchedule>();

            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                string query = @"
                    SELECT *
                    FROM EMISchedules
                    WHERE Status = 'Pending'
                    AND DueDate < CAST(GETDATE() AS DATE)
                    ORDER BY DueDate";

                SqlCommand cmd =
                    new SqlCommand(
                        query,
                        con);

                con.Open();

                using (SqlDataReader dr =
                       cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(MapEMI(dr));
                    }
                }
            }

            return View(list);
        }


        // =====================================================
        // 9. PAYMENT HISTORY
        // =====================================================

        public IActionResult History(int applicationId)
        {
            List<EMISchedule> list =
                new List<EMISchedule>();

            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                string query = @"
                    SELECT *
                    FROM EMISchedules
                    WHERE ApplicationId = @ApplicationId
                    AND Status = 'Paid'
                    ORDER BY PaymentDate DESC";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@ApplicationId",
                    applicationId);

                con.Open();

                using (SqlDataReader dr =
                       cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(MapEMI(dr));
                    }
                }
            }

            return View(list);
        }


        private EMISchedule? GetEMI(int id)
        {
            EMISchedule? emi = null;

            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                string query = @"
                    SELECT *
                    FROM EMISchedules
                    WHERE EMIId = @EMIId";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@EMIId",
                    id);

                con.Open();

                using (SqlDataReader dr =
                       cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        emi = MapEMI(dr);
                    }
                }
            }

            return emi;
        }


        // =====================================================
        // COMMON - STATUS LIST
        // =====================================================

        private List<EMISchedule> GetByStatus(
            string status)
        {
            List<EMISchedule> list =
                new List<EMISchedule>();

            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                string query = @"
                    SELECT *
                    FROM EMISchedules
                    WHERE Status = @Status
                    ORDER BY DueDate";

                SqlCommand cmd =
                    new SqlCommand(
                        query,
                        con);

                cmd.Parameters.AddWithValue(
                    "@Status",
                    status);

                con.Open();

                using (SqlDataReader dr =
                       cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(MapEMI(dr));
                    }
                }
            }

            return list;
        }


        // =====================================================
        // COMMON - MAP DATA
        // =====================================================

        private EMISchedule MapEMI(
            SqlDataReader dr)
        {
            return new EMISchedule
            {
                EMIId =
                    Convert.ToInt32(
                        dr["EMIId"]),

                ApplicationId =
                    Convert.ToInt32(
                        dr["ApplicationId"]),

                CustomerId =
                    Convert.ToInt32(
                        dr["CustomerId"]),

                EMINumber =
                    Convert.ToInt32(
                        dr["EMINumber"]),

                DueDate =
                    Convert.ToDateTime(
                        dr["DueDate"]),

                EMIAmount =
                    Convert.ToDecimal(
                        dr["EMIAmount"]),

                PrincipalAmount =
                    Convert.ToDecimal(
                        dr["PrincipalAmount"]),

                InterestAmount =
                    Convert.ToDecimal(
                        dr["InterestAmount"]),

                PaidAmount =
                    Convert.ToDecimal(
                        dr["PaidAmount"]),

                RemainingAmount =
                    Convert.ToDecimal(
                        dr["RemainingAmount"]),

                PaymentDate =
                    dr["PaymentDate"] == DBNull.Value
                    ? null
                    : Convert.ToDateTime(
                        dr["PaymentDate"]),

                Status =
                    dr["Status"]?.ToString()
                    ?? "Pending",

                Remarks =
                    dr["Remarks"] == DBNull.Value
                    ? null
                    : dr["Remarks"].ToString()
            };
        }
    }
}