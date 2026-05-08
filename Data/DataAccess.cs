using System.Data;
using Microsoft.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using System.Diagnostics;
using iJewelleryApi.Services;

namespace iJewelleryApi
{
    public class DataAccess
    {

        private readonly IConfiguration _config;
        private readonly BusinessContext _businessContext;

        #region Comman methods

        public DataAccess(IConfiguration config, BusinessContext businessContext)
        {
            _config = config;
            _businessContext = businessContext;
        }

        public SqlConnection GetSqlConnection()
        {
            var businessId = _businessContext.BusinessId ?? 1; // default to 1 if null

            var databaseName = _config[$"AppSettings:BusinessDatabases:{businessId}"];

            if (string.IsNullOrEmpty(databaseName))
                throw new Exception($"No database configured for BusinessId {businessId}");

            var builder = new SqlConnectionStringBuilder
            {
                DataSource = _config["AppSettings:ServerName"],
                InitialCatalog = databaseName,
                UserID = _config["AppSettings:DbUsername"],
                Password = _config["AppSettings:DbPassword"],
                TrustServerCertificate = true
            };

            return new SqlConnection(builder.ConnectionString);
        }

        public double GetTotalGSTAfterRounding(double ConsultationFee, double ProcedureFee, double GSTPercent, double GSTTotalOtherFee)
        {

            SqlConnection conn = GetSqlConnection();
            DataTable dtVoidReason = new DataTable();
            try
            {
                conn.Open();

                SqlDataAdapter command = new SqlDataAdapter("SELECT CONVERT(DECIMAL(30,2),((ISNULL(" + ConsultationFee + ",0))* (" + GSTPercent + "*0.01)) + ((ISNULL(" + ProcedureFee + ",0)) * (ISNULL(" + GSTPercent + ",0)*0.01))+ (ISNULL(" + GSTTotalOtherFee + ",0)))", conn);
                command.Fill(dtVoidReason);
            }
            catch (SqlException ex)
            {
                throw new Exception(String.Format("Error when trying to connect to" +
                    " {0}, Procedure {1}. Message: {2}", ex.Server, ex.Procedure, ex.Message));
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
                conn = null;
            }
            return Convert.ToDouble(dtVoidReason.Rows[0][0].ToString());

        }
        public decimal ConvertDecimalRound(decimal Fee)
        {

            SqlConnection conn = GetSqlConnection();
            DataTable dtVoidReason = new DataTable();
            try
            {
                conn.Open();

                SqlDataAdapter command = new SqlDataAdapter("SELECT CONVERT(DECIMAL(30, 2), ISNULL(" + Fee + ", 0))", conn);
                command.Fill(dtVoidReason);


            }
            catch (SqlException ex)
            {
                throw new Exception(String.Format("Error when trying to connect to" +
                    " {0}, Procedure {1}. Message: {2}", ex.Server, ex.Procedure, ex.Message));
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
                conn = null;
            }
            return Convert.ToDecimal(dtVoidReason.Rows[0][0].ToString());

        }
        public int GetMonthsBetween(DateTime LoanDate, DateTime ToDate)
        {

            SqlConnection conn = GetSqlConnection();
            DataTable dtVoidReason = new DataTable();
            try
            {
                conn.Open();
                string sql = "SELECT dbo.[iJewellery_Get_Months_BetWeen]('" + LoanDate.ToString() + "','" + ToDate.ToString() + "')";
                SqlDataAdapter command = new SqlDataAdapter(sql, conn);
                command.Fill(dtVoidReason);
            }
            catch (SqlException ex)
            {
                throw new Exception(String.Format("Error when trying to connect to" +
                    " {0}, Procedure {1}. Message: {2}", ex.Server, ex.Procedure, ex.Message));
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
                conn = null;
            }
            return Convert.ToInt16(dtVoidReason.Rows[0][0].ToString());

        }
        public int GetMaxLoanNumber()
        {

            SqlConnection conn = GetSqlConnection();
            DataTable dtVoidReason = new DataTable();
            try
            {
                conn.Open();

                SqlDataAdapter command = new SqlDataAdapter("SELECT ISNULL(Max(LoanNumber),0) from mchoksi.m_Loans", conn);
                command.Fill(dtVoidReason);


            }
            catch (SqlException ex)
            {
                throw new Exception(String.Format("Error when trying to connect to" +
                    " {0}, Procedure {1}. Message: {2}", ex.Server, ex.Procedure, ex.Message));
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
                conn = null;
            }
            return Convert.ToInt16(dtVoidReason.Rows[0][0].ToString()) + 1;

        }
        public bool GetUserAuthentication(string pageURL, string UserId)
        {
            SqlConnection conn = GetSqlConnection();
            DataTable dtItemType = new DataTable();
            try
            {
                conn.Open();
                SqlDataAdapter command = new SqlDataAdapter("iJewellery_Get_UserAuthentication", conn);
                command.SelectCommand.CommandType = CommandType.StoredProcedure;

                SqlParameter pPageName = new SqlParameter("@PageName", SqlDbType.VarChar);
                pPageName.Value = pageURL;
                command.SelectCommand.Parameters.Add(pPageName);

                SqlParameter pUserId = new SqlParameter("@UserName", SqlDbType.VarChar);
                pUserId.Value = UserId;
                command.SelectCommand.Parameters.Add(pUserId);

                command.Fill(dtItemType);

                if (dtItemType.Rows.Count > 0)
                {
                    return Convert.ToBoolean(dtItemType.Rows[0][0]);

                }
                else
                {
                    return false;
                }
            }
            catch (SqlException ex)
            {
                throw new Exception(String.Format("Error when trying to connect to" +
                    " {0}, Procedure {1}. Message: {2}", ex.Server, ex.Procedure, ex.Message));
            }
            // Always, always make sure that the connection is closed.
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

                conn = null;
            }
        }
        public DataTable GetUserAuthenticationAll(string pageURL, string UserId)
        {

            SqlConnection conn = GetSqlConnection();
            DataTable dtItemType = new DataTable();
            try
            {
                conn.Open();
                SqlDataAdapter command = new SqlDataAdapter("iJewellery_Get_UserAuthentication", conn);
                command.SelectCommand.CommandType = CommandType.StoredProcedure;

                SqlParameter pPageName = new SqlParameter("@PageName", SqlDbType.VarChar);
                pPageName.Value = pageURL;
                command.SelectCommand.Parameters.Add(pPageName);

                SqlParameter pUserId = new SqlParameter("@UserName", SqlDbType.VarChar);
                pUserId.Value = UserId;
                command.SelectCommand.Parameters.Add(pUserId);

                command.Fill(dtItemType);

                return dtItemType;
            }
            catch (SqlException ex)
            {
                throw new Exception(String.Format("Error when trying to connect to" +
                    " {0}, Procedure {1}. Message: {2}", ex.Server, ex.Procedure, ex.Message));
            }
            // Always, always make sure that the connection is closed.
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

                conn = null;
            }
        }

        public bool ValidateUser(string username, string password)
        {
            string hashedPassword = HashPassword(password); // Hash the entered password

            using (SqlConnection conn = GetSqlConnection())
            {
                string query = "SELECT COUNT(1) FROM mchoksi.Users WHERE UserName = @UserID AND PasswordHash = @PasswordHash";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserID", username);
                    cmd.Parameters.AddWithValue("@PasswordHash", hashedPassword);

                    conn.Open();
                    int count = (int)cmd.ExecuteScalar();
                    return count > 0;
                }
            }
        }

        private string HashPassword(string password)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2")); // Convert to lowercase hex
                }
                return builder.ToString();
            }
        }
        #endregion

        #region Bill
        public int GetNewBillNo()
        {
            SqlConnection conn = GetSqlConnection();
            DataTable dtItemType = new DataTable();

            try
            {
                conn.Open();
                SqlDataAdapter command = new SqlDataAdapter("iJewellery_Get_BillNo", conn);
                command.SelectCommand.CommandType = CommandType.StoredProcedure;

                command.Fill(dtItemType);
                return Convert.ToInt16(dtItemType.Rows[0][0]);
            }
            catch (SqlException ex)
            {
                throw new Exception(String.Format("Error when trying to connect to" +
                    " {0}, Procedure {1}. Message: {2}", ex.Server, ex.Procedure, ex.Message));
            }
            // Always, always make sure that the connection is closed.
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

                conn = null;
            }
        }
        public DataTable InsertBillItems(int BillNumber, int MetalID, int ItemTypeID, decimal MetalPrice, decimal ItemPrice, decimal MetalWeight, string CreatedBy)
        {
            SqlConnection conn = GetSqlConnection();
            DataTable RetDS = new DataTable();
            try
            {
                conn.Open();
                SqlDataAdapter command = new SqlDataAdapter("iJewellery_INSERT_BillItems", conn);
                command.SelectCommand.CommandType = CommandType.StoredProcedure;

                SqlParameter pBillNumber = new SqlParameter("@BillNumber", SqlDbType.BigInt);
                pBillNumber.Value = BillNumber;
                command.SelectCommand.Parameters.Add(pBillNumber);

                SqlParameter pMetalID = new SqlParameter("@MetalID", SqlDbType.Int);
                pMetalID.Value = MetalID;
                command.SelectCommand.Parameters.Add(pMetalID);

                SqlParameter pItemTypeID = new SqlParameter("@ItemTypeID", SqlDbType.Int);
                pItemTypeID.Value = ItemTypeID;
                command.SelectCommand.Parameters.Add(pItemTypeID);

                SqlParameter pMetalPrice = new SqlParameter("@MetalPrice", SqlDbType.Money);
                pMetalPrice.Value = MetalPrice;
                command.SelectCommand.Parameters.Add(pMetalPrice);

                SqlParameter pMetalWeight = new SqlParameter("@MetalWeight", SqlDbType.Decimal);
                pMetalWeight.Value = MetalWeight;
                command.SelectCommand.Parameters.Add(pMetalWeight);

                SqlParameter pItemPrice = new SqlParameter("@ItemPrice", SqlDbType.Money);
                pItemPrice.Value = ItemPrice;
                command.SelectCommand.Parameters.Add(pItemPrice);

                SqlParameter pCreatedBy = new SqlParameter("@CreatedBy", SqlDbType.VarChar, 20);
                pCreatedBy.Value = CreatedBy;
                command.SelectCommand.Parameters.Add(pCreatedBy);

                command.Fill(RetDS);
                return RetDS;

            }
            catch (SqlException ex)
            {
                throw new Exception(String.Format("Error when trying to connect to" +
                    " {0}, Procedure {1}. Message: {2}", ex.Server, ex.Procedure, ex.Message));
                //return false;
            }
            // Always, always make sure that the connection is closed.
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

                conn = null;
            }
        }
        public DataTable InsertBill(int BillNumber, string BillName, string BillAddress, decimal BillMobile, DateTime BillDate, decimal BillTotalAmount, decimal BillKasarAmount,
                                    decimal BillAagadNaBakiAmount, decimal BillBhangarAmount, decimal BillFinalPaymentAmount, decimal BillBakiAmount, string CreatedBy)
        {
            SqlConnection conn = GetSqlConnection();
            DataTable RetDS = new DataTable();
            try
            {
                conn.Open();
                SqlDataAdapter command = new SqlDataAdapter("iJewellery_Insert_Bill", conn);
                command.SelectCommand.CommandType = CommandType.StoredProcedure;

                SqlParameter pBillNumber = new SqlParameter("@BillNumber", SqlDbType.BigInt);
                pBillNumber.Value = BillNumber;
                command.SelectCommand.Parameters.Add(pBillNumber);

                SqlParameter pBillDate = new SqlParameter("@BillDate", SqlDbType.Date);
                pBillDate.Value = BillDate;
                command.SelectCommand.Parameters.Add(pBillDate);

                SqlParameter pBillName = new SqlParameter("@BillCName", SqlDbType.NVarChar);
                pBillName.Value = BillName;
                command.SelectCommand.Parameters.Add(pBillName);

                SqlParameter pBillAddress = new SqlParameter("@BillCAddress", SqlDbType.NVarChar);
                pBillAddress.Value = BillAddress;
                command.SelectCommand.Parameters.Add(pBillAddress);

                SqlParameter pBillMobile = new SqlParameter("@BillCMobile", SqlDbType.Decimal);
                pBillMobile.Value = BillMobile;
                command.SelectCommand.Parameters.Add(pBillMobile);

                SqlParameter pBillTotalAmount = new SqlParameter("@BillTotalAmount", SqlDbType.Decimal);
                pBillTotalAmount.Value = BillTotalAmount;
                command.SelectCommand.Parameters.Add(pBillTotalAmount);

                SqlParameter pBillKasar = new SqlParameter("@BillKasarAmount", SqlDbType.Decimal);
                pBillKasar.Value = BillKasarAmount;
                command.SelectCommand.Parameters.Add(pBillKasar);

                SqlParameter pBillAagadNaBaki = new SqlParameter("@BillAagadNaBaki", SqlDbType.Decimal);
                pBillAagadNaBaki.Value = BillAagadNaBakiAmount;
                command.SelectCommand.Parameters.Add(pBillAagadNaBaki);

                SqlParameter pBillBhangar = new SqlParameter("@BillBhangarAmount", SqlDbType.Decimal);
                pBillBhangar.Value = BillBhangarAmount;
                command.SelectCommand.Parameters.Add(pBillBhangar);

                SqlParameter pBillFinalPayment = new SqlParameter("@BillFinalPayment", SqlDbType.Decimal);
                pBillFinalPayment.Value = BillFinalPaymentAmount;
                command.SelectCommand.Parameters.Add(pBillFinalPayment);

                SqlParameter pBillBaki = new SqlParameter("@BillBakiAmount", SqlDbType.Decimal);
                pBillBaki.Value = BillBakiAmount;
                command.SelectCommand.Parameters.Add(pBillBaki);

                SqlParameter pCreatedBy = new SqlParameter("@CreatedBy", SqlDbType.VarChar, 20);
                pCreatedBy.Value = CreatedBy;
                command.SelectCommand.Parameters.Add(pCreatedBy);

                command.Fill(RetDS);
                return RetDS;

            }
            catch (SqlException ex)
            {
                throw new Exception(String.Format("Error when trying to connect to" +
                    " {0}, Procedure {1}. Message: {2}", ex.Server, ex.Procedure, ex.Message));
                //return false;
            }
            // Always, always make sure that the connection is closed.
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

                conn = null;
            }
        }
        public DataTable GetBill(int BillNumber)
        {
            SqlConnection conn = GetSqlConnection();
            DataTable dtItemType = new DataTable();

            try
            {
                conn.Open();
                SqlDataAdapter command = new SqlDataAdapter("iJewellery_GET_Bill", conn);
                command.SelectCommand.CommandType = CommandType.StoredProcedure;

                SqlParameter pLoanNumber = new SqlParameter("@BIllNumber", SqlDbType.BigInt);
                pLoanNumber.Value = BillNumber;
                command.SelectCommand.Parameters.Add(pLoanNumber);

                command.Fill(dtItemType);
                return dtItemType;
            }
            catch (SqlException ex)
            {
                throw new Exception(String.Format("Error when trying to connect to" +
                    " {0}, Procedure {1}. Message: {2}", ex.Server, ex.Procedure, ex.Message));
            }
            // Always, always make sure that the connection is closed.
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

                conn = null;
            }
        }
        public DataTable GetBillItems(int BillNumber)
        {
            SqlConnection conn = GetSqlConnection();
            DataTable dtItemType = new DataTable();

            try
            {
                conn.Open();
                SqlDataAdapter command = new SqlDataAdapter("iJewellery_GET_BillItems", conn);
                command.SelectCommand.CommandType = CommandType.StoredProcedure;

                SqlParameter pLoanNumber = new SqlParameter("@BIllNumber", SqlDbType.BigInt);
                pLoanNumber.Value = BillNumber;
                command.SelectCommand.Parameters.Add(pLoanNumber);

                command.Fill(dtItemType);
                return dtItemType;
            }
            catch (SqlException ex)
            {
                throw new Exception(String.Format("Error when trying to connect to" +
                    " {0}, Procedure {1}. Message: {2}", ex.Server, ex.Procedure, ex.Message));
            }
            // Always, always make sure that the connection is closed.
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

                conn = null;
            }
        }
        public DataTable DeleteBillItem(int BillNumber, int BIllItemID)
        {
            SqlConnection conn = GetSqlConnection();
            DataTable dtItemType = new DataTable();

            try
            {
                conn.Open();
                SqlDataAdapter command = new SqlDataAdapter("iJewellery_Delete_BillItem", conn);
                command.SelectCommand.CommandType = CommandType.StoredProcedure;

                SqlParameter pLoanNumber = new SqlParameter("@BIllNumber", SqlDbType.BigInt);
                pLoanNumber.Value = BillNumber;
                command.SelectCommand.Parameters.Add(pLoanNumber);

                SqlParameter pBillItemID = new SqlParameter("@BIllItemID", SqlDbType.BigInt);
                pBillItemID.Value = BIllItemID;
                command.SelectCommand.Parameters.Add(pBillItemID);

                command.Fill(dtItemType);
                return dtItemType;
            }
            catch (SqlException ex)
            {
                throw new Exception(String.Format("Error when trying to connect to" +
                    " {0}, Procedure {1}. Message: {2}", ex.Server, ex.Procedure, ex.Message));
            }
            // Always, always make sure that the connection is closed.
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

                conn = null;
            }
        }
        #endregion

        #region Loan
        public DataTable GetAllVillages()
        {
            SqlConnection conn = GetSqlConnection();
            DataTable dtItemType = new DataTable();

            try
            {
                conn.Open();
                SqlDataAdapter command = new SqlDataAdapter("iJewellery_GET_ALL_Villages", conn);
                command.SelectCommand.CommandType = CommandType.StoredProcedure;

                command.Fill(dtItemType);
                return dtItemType;
            }
            catch (SqlException ex)
            {
                throw new Exception(String.Format("Error when trying to connect to" +
                    " {0}, Procedure {1}. Message: {2}", ex.Server, ex.Procedure, ex.Message));
            }
            // Always, always make sure that the connection is closed.
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

                conn = null;
            }
        }
        public DataTable GetAllItemType()
        {
            SqlConnection conn = GetSqlConnection();
            DataTable dtItemType = new DataTable();

            try
            {
                conn.Open();
                SqlDataAdapter command = new SqlDataAdapter("iJewellery_GET_ALL_ItemType", conn);
                command.SelectCommand.CommandType = CommandType.StoredProcedure;

                command.Fill(dtItemType);
                return dtItemType;
            }
            catch (SqlException ex)
            {
                throw new Exception(String.Format("Error when trying to connect to" +
                    " {0}, Procedure {1}. Message: {2}", ex.Server, ex.Procedure, ex.Message));
            }
            // Always, always make sure that the connection is closed.
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

                conn = null;
            }
        }
        public DataTable GetAllMetalType()
        {
            SqlConnection conn = GetSqlConnection();
            DataTable dtItemType = new DataTable();

            try
            {
                conn.Open();
                SqlDataAdapter command = new SqlDataAdapter("iJewellery_GET_ALL_MetalType", conn);
                command.SelectCommand.CommandType = CommandType.StoredProcedure;

                command.Fill(dtItemType);
                return dtItemType;
            }
            catch (SqlException ex)
            {
                throw new Exception(String.Format("Error when trying to connect to" +
                    " {0}, Procedure {1}. Message: {2}", ex.Server, ex.Procedure, ex.Message));
            }
            // Always, always make sure that the connection is closed.
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

                conn = null;
            }
        }
        public DataTable Get_LoanSourceWiseAmountTotal()
        {
            SqlConnection conn = GetSqlConnection();
            DataTable dtItemType = new DataTable();

            try
            {
                conn.Open();
                SqlDataAdapter command = new SqlDataAdapter("RPT_GET_LoanSourceWiseAmountTotal", conn);
                command.SelectCommand.CommandType = CommandType.StoredProcedure;

                command.Fill(dtItemType);
                return dtItemType;
            }
            catch (SqlException ex)
            {
                throw new Exception(String.Format("Error when trying to connect to" +
                    " {0}, Procedure {1}. Message: {2}", ex.Server, ex.Procedure, ex.Message));
            }
            // Always, always make sure that the connection is closed.
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

                conn = null;
            }
        }
        public DataTable GetAllLoanSource()
        {
            SqlConnection conn = GetSqlConnection();
            DataTable dtItemType = new DataTable();

            try
            {
                conn.Open();
                SqlDataAdapter command = new SqlDataAdapter("iJewellery_Get_All_LoanSource", conn);
                command.SelectCommand.CommandType = CommandType.StoredProcedure;

                command.Fill(dtItemType);
                return dtItemType;
            }
            catch (SqlException ex)
            {
                throw new Exception(String.Format("Error when trying to connect to" +
                    " {0}, Procedure {1}. Message: {2}", ex.Server, ex.Procedure, ex.Message));
            }
            // Always, always make sure that the connection is closed.
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

                conn = null;
            }
        }
        public DataTable GetAllLoanSourceUpdateLog()
        {
            SqlConnection conn = GetSqlConnection();
            DataTable dtItemType = new DataTable();

            try
            {
                conn.Open();
                SqlDataAdapter command = new SqlDataAdapter("iJewellery_Get_All_LoanSourceUpdateLog", conn);
                command.SelectCommand.CommandType = CommandType.StoredProcedure;

                command.Fill(dtItemType);
                return dtItemType;
            }
            catch (SqlException ex)
            {
                throw new Exception(String.Format("Error when trying to connect to" +
                    " {0}, Procedure {1}. Message: {2}", ex.Server, ex.Procedure, ex.Message));
            }
            // Always, always make sure that the connection is closed.
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

                conn = null;
            }
        }
        public DataTable GetAllLoans(Int64 LoanNumber)
        {
            SqlConnection conn = GetSqlConnection();
            DataTable dtItemType = new DataTable();

            try
            {
                conn.Open();
                SqlDataAdapter command = new SqlDataAdapter("ijewellery_GET_ALL_LOANS", conn);
                command.SelectCommand.CommandType = CommandType.StoredProcedure;

                SqlParameter pLoanNumber = new SqlParameter("@LoanNumber", SqlDbType.BigInt);
                pLoanNumber.Value = LoanNumber;
                command.SelectCommand.Parameters.Add(pLoanNumber);

                command.Fill(dtItemType);
                return dtItemType;
            }
            catch (SqlException ex)
            {
                throw new Exception(String.Format("Error when trying to connect to" +
                    " {0}, Procedure {1}. Message: {2}", ex.Server, ex.Procedure, ex.Message));
            }
            // Always, always make sure that the connection is closed.
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

                conn = null;
            }
        }
        public DataTable GetAllLoansFromMobile(string Mobile)
        {
            SqlConnection conn = GetSqlConnection();
            DataTable dtItemType = new DataTable();

            try
            {
                conn.Open();
                SqlDataAdapter command = new SqlDataAdapter("iJewellery_Get_All_Loans_FromMobile", conn);
                command.SelectCommand.CommandType = CommandType.StoredProcedure;

                SqlParameter pMobile = new SqlParameter("@Mobile", SqlDbType.BigInt);
                pMobile.Value = Mobile;
                command.SelectCommand.Parameters.Add(pMobile);

                command.Fill(dtItemType);
                return dtItemType;
            }
            catch (SqlException ex)
            {
                throw new Exception(String.Format("Error when trying to connect to" +
                    " {0}, Procedure {1}. Message: {2}", ex.Server, ex.Procedure, ex.Message));
            }
            // Always, always make sure that the connection is closed.
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

                conn = null;
            }
        }
        public DataTable GetAllLoansByName(string Name)
        {
            SqlConnection conn = GetSqlConnection();
            DataTable dtItemType = new DataTable();

            try
            {
                conn.Open();
                SqlDataAdapter command = new SqlDataAdapter("iJewellery_Get_All_Loans_ByName", conn);
                command.SelectCommand.CommandType = CommandType.StoredProcedure;

                SqlParameter pName = new SqlParameter("@Name", SqlDbType.NVarChar, 2000);
                pName.Value = Name;
                command.SelectCommand.Parameters.Add(pName);

                command.Fill(dtItemType);
                return dtItemType;
            }
            catch (SqlException ex)
            {
                throw new Exception(String.Format("Error when trying to connect to" +
                    " {0}, Procedure {1}. Message: {2}", ex.Server, ex.Procedure, ex.Message));
            }
            // Always, always make sure that the connection is closed.
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

                conn = null;
            }
        }
        public DataTable GetAllLoansByAddress(string Address)
        {
            SqlConnection conn = GetSqlConnection();
            DataTable dtItemType = new DataTable();

            try
            {
                conn.Open();
                SqlDataAdapter command = new SqlDataAdapter("iJewellery_Get_All_Loans_ByAddress", conn);
                command.SelectCommand.CommandType = CommandType.StoredProcedure;

                SqlParameter pAddress = new SqlParameter("@Address", SqlDbType.NVarChar, 2000);
                pAddress.Value = Address;
                command.SelectCommand.Parameters.Add(pAddress);

                command.Fill(dtItemType);
                return dtItemType;
            }
            catch (SqlException ex)
            {
                throw new Exception(String.Format("Error when trying to connect to" +
                    " {0}, Procedure {1}. Message: {2}", ex.Server, ex.Procedure, ex.Message));
            }
            // Always, always make sure that the connection is closed.
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

                conn = null;
            }
        }
        public DataTable GetAllLoansBySource(int LoanSourceID)
        {
            SqlConnection conn = GetSqlConnection();
            DataTable dtItemType = new DataTable();

            try
            {
                conn.Open();
                SqlDataAdapter command = new SqlDataAdapter("iJewellery_Get_All_Loans_BySource", conn);
                command.SelectCommand.CommandType = CommandType.StoredProcedure;

                SqlParameter pLoanSourceID = new SqlParameter("@LoanSourceID", SqlDbType.NVarChar, 2000);
                pLoanSourceID.Value = LoanSourceID;
                command.SelectCommand.Parameters.Add(pLoanSourceID);

                command.Fill(dtItemType);
                return dtItemType;
            }
            catch (SqlException ex)
            {
                throw new Exception(String.Format("Error when trying to connect to" +
                    " {0}, Procedure {1}. Message: {2}", ex.Server, ex.Procedure, ex.Message));
            }
            // Always, always make sure that the connection is closed.
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

                conn = null;
            }
        }
        public DataTable GetLoanForClosure(Int64 LoanNumber)
        {
            SqlConnection conn = GetSqlConnection();
            DataTable dtItemType = new DataTable();

            try
            {
                conn.Open();
                SqlDataAdapter command = new SqlDataAdapter("iJewellery_Get_Loan_For_Closure", conn);
                command.SelectCommand.CommandType = CommandType.StoredProcedure;

                SqlParameter pLoanNumber = new SqlParameter("@LoanNumber", SqlDbType.BigInt);
                pLoanNumber.Value = LoanNumber;
                command.SelectCommand.Parameters.Add(pLoanNumber);

                command.Fill(dtItemType);
                return dtItemType;
            }
            catch (SqlException ex)
            {
                throw new Exception(String.Format("Error when trying to connect to" +
                    " {0}, Procedure {1}. Message: {2}", ex.Server, ex.Procedure, ex.Message));
            }
            // Always, always make sure that the connection is closed.
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

                conn = null;
            }
        }
        public DataTable GetMissingLoanNumbers()
        {
            SqlConnection conn = GetSqlConnection();
            DataTable dtItemType = new DataTable();

            try
            {
                conn.Open();
                SqlDataAdapter command = new SqlDataAdapter("iJewellery_GET_MISSING_LOANS_ENTRY", conn);
                command.SelectCommand.CommandType = CommandType.StoredProcedure;

                command.Fill(dtItemType);
                return dtItemType;
            }
            catch (SqlException ex)
            {
                throw new Exception(String.Format("Error when trying to connect to" +
                    " {0}, Procedure {1}. Message: {2}", ex.Server, ex.Procedure, ex.Message));
            }
            // Always, always make sure that the connection is closed.
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

                conn = null;
            }
        }
        public DataTable GetInterestEarned()
        {
            SqlConnection conn = GetSqlConnection();
            DataTable dtItemType = new DataTable();

            try
            {
                conn.Open();
                SqlDataAdapter command = new SqlDataAdapter("iJewellery_Get_AllSourceWise_InterestEarned", conn);
                command.SelectCommand.CommandType = CommandType.StoredProcedure;

                command.Fill(dtItemType);
                return dtItemType;
            }
            catch (SqlException ex)
            {
                throw new Exception(String.Format("Error when trying to connect to" +
                    " {0}, Procedure {1}. Message: {2}", ex.Server, ex.Procedure, ex.Message));
            }
            // Always, always make sure that the connection is closed.
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

                conn = null;
            }
        }
        public DataSet GetDailyTransaction()
        {
            SqlConnection conn = GetSqlConnection();
            DataSet dtItemType = new DataSet();

            try
            {
                conn.Open();
                SqlDataAdapter command = new SqlDataAdapter("iJewellery_GET_DailyTransaction", conn);
                command.SelectCommand.CommandType = CommandType.StoredProcedure;

                command.Fill(dtItemType);
                return dtItemType;
            }
            catch (SqlException ex)
            {
                throw new Exception(String.Format("Error when trying to connect to" +
                    " {0}, Procedure {1}. Message: {2}", ex.Server, ex.Procedure, ex.Message));
            }
            // Always, always make sure that the connection is closed.
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

                conn = null;
            }
        }
        public DataTable GetLoanTransactions(Int64 LoanNumber)
        {
            SqlConnection conn = GetSqlConnection();
            DataTable dtItemType = new DataTable();
            try
            {
                conn.Open();
                SqlDataAdapter command = new SqlDataAdapter("iJewellery_GET_LoanTransactions", conn);
                command.SelectCommand.CommandType = CommandType.StoredProcedure;

                SqlParameter pLoanNumber = new SqlParameter("@LoanNumber", SqlDbType.BigInt);
                pLoanNumber.Value = LoanNumber;
                command.SelectCommand.Parameters.Add(pLoanNumber);

                command.Fill(dtItemType);
                return dtItemType;
            }
            catch (SqlException ex)
            {
                throw new Exception(String.Format("Error when trying to connect to" +
                    " {0}, Procedure {1}. Message: {2}", ex.Server, ex.Procedure, ex.Message));
            }
            // Always, always make sure that the connection is closed.
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
                conn = null;
            }
        }
        public DataTable InsertLoan(string LoanNumber, DateTime LoanDate, string Name, string Address, string Phone, string MetalType, double MetalPrice, long ItemTypeID, double ItemWeight, string ItemDescription, double LoanAmount, long LoanSourceID, string CreatedBy)
        {
            SqlConnection conn = GetSqlConnection();
            DataTable RetDS = new DataTable();
            try
            {
                conn.Open();
                SqlDataAdapter command = new SqlDataAdapter("iJewellery_Insert_Loan", conn);
                command.SelectCommand.CommandType = CommandType.StoredProcedure;

                SqlParameter pLoanNumber = new SqlParameter("@LoanNumber", SqlDbType.BigInt);
                pLoanNumber.Value = LoanNumber;
                command.SelectCommand.Parameters.Add(pLoanNumber);

                SqlParameter pLoanDate = new SqlParameter("@LoanDate", SqlDbType.DateTime);
                pLoanDate.Value = LoanDate;
                command.SelectCommand.Parameters.Add(pLoanDate);

                SqlParameter pName = new SqlParameter("@Name", SqlDbType.NVarChar, -1);
                pName.Value = Name;
                command.SelectCommand.Parameters.Add(pName);

                SqlParameter pAddress = new SqlParameter("@Address", SqlDbType.NVarChar, -1);
                pAddress.Value = Address;
                command.SelectCommand.Parameters.Add(pAddress);

                SqlParameter pPhone = new SqlParameter("@Phone", SqlDbType.Char, 15);
                pPhone.Value = Phone;
                command.SelectCommand.Parameters.Add(pPhone);

                SqlParameter pMetalType = new SqlParameter("@MetalType", SqlDbType.Char, 10);
                pMetalType.Value = MetalType;
                command.SelectCommand.Parameters.Add(pMetalType);

                SqlParameter pMetalPrice = new SqlParameter("@MetalPrice", SqlDbType.Money);
                pMetalPrice.Value = MetalPrice;
                command.SelectCommand.Parameters.Add(pMetalPrice);

                SqlParameter pItemTypeID = new SqlParameter("@ItemTypeID", SqlDbType.BigInt);
                pItemTypeID.Value = ItemTypeID;
                command.SelectCommand.Parameters.Add(pItemTypeID);

                SqlParameter pItemWeight = new SqlParameter("@ItemWeight", SqlDbType.Decimal);
                pItemWeight.Value = ItemWeight;
                command.SelectCommand.Parameters.Add(pItemWeight);

                SqlParameter pItemDescription = new SqlParameter("@ItemDescription", SqlDbType.NVarChar, -1);
                pItemDescription.Value = ItemDescription;
                command.SelectCommand.Parameters.Add(pItemDescription);

                SqlParameter pLoanAmount = new SqlParameter("@LoanAmount", SqlDbType.Money);
                pLoanAmount.Value = LoanAmount;
                command.SelectCommand.Parameters.Add(pLoanAmount);

                SqlParameter pLoanSourceID = new SqlParameter("@LoanSourceID", SqlDbType.BigInt);
                pLoanSourceID.Value = LoanSourceID;
                command.SelectCommand.Parameters.Add(pLoanSourceID);

                SqlParameter pCreatedBy = new SqlParameter("@CreatedBy", SqlDbType.VarChar, 10);
                pCreatedBy.Value = CreatedBy;
                command.SelectCommand.Parameters.Add(pCreatedBy);

                command.Fill(RetDS);
                return RetDS;

            }
            catch (SqlException ex)
            {
                throw new Exception(String.Format("Error when trying to connect to" +
                    " {0}, Procedure {1}. Message: {2}", ex.Server, ex.Procedure, ex.Message));
                //return false;
            }
            // Always, always make sure that the connection is closed.
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

                conn = null;
            }

        }
        public DataTable UpdateLoan(string LoanNumber, DateTime LoanDate, string Name, string Address, string Phone, string MetalType, double MetalPrice, long ItemTypeID, double ItemWeight, string ItemDescription, double LoanAmount, long LoanSourceID, int IsClosure, string CreatedBy)
        {
            SqlConnection conn = GetSqlConnection();
            DataTable RetDS = new DataTable();
            try
            {
                conn.Open();
                SqlDataAdapter command = new SqlDataAdapter("iJewellery_Update_Loan", conn);
                command.SelectCommand.CommandType = CommandType.StoredProcedure;

                SqlParameter pLoanNumber = new SqlParameter("@LoanNumber", SqlDbType.BigInt);
                pLoanNumber.Value = LoanNumber;
                command.SelectCommand.Parameters.Add(pLoanNumber);

                SqlParameter pLoanDate = new SqlParameter("@LoanDate", SqlDbType.DateTime);
                pLoanDate.Value = LoanDate;
                command.SelectCommand.Parameters.Add(pLoanDate);

                SqlParameter pName = new SqlParameter("@Name", SqlDbType.NVarChar, -1);
                pName.Value = Name;
                command.SelectCommand.Parameters.Add(pName);

                SqlParameter pAddress = new SqlParameter("@Address", SqlDbType.NVarChar, -1);
                pAddress.Value = Address;
                command.SelectCommand.Parameters.Add(pAddress);

                SqlParameter pPhone = new SqlParameter("@Phone", SqlDbType.Char, 15);
                pPhone.Value = Phone;
                command.SelectCommand.Parameters.Add(pPhone);

                SqlParameter pMetalType = new SqlParameter("@MetalType", SqlDbType.Char, 10);
                pMetalType.Value = MetalType;
                command.SelectCommand.Parameters.Add(pMetalType);

                SqlParameter pMetalPrice = new SqlParameter("@MetalPrice", SqlDbType.Money);
                pMetalPrice.Value = MetalPrice;
                command.SelectCommand.Parameters.Add(pMetalPrice);

                SqlParameter pItemTypeID = new SqlParameter("@ItemTypeID", SqlDbType.BigInt);
                pItemTypeID.Value = ItemTypeID;
                command.SelectCommand.Parameters.Add(pItemTypeID);

                SqlParameter pItemWeight = new SqlParameter("@ItemWeight", SqlDbType.Decimal);
                pItemWeight.Value = ItemWeight;
                command.SelectCommand.Parameters.Add(pItemWeight);

                SqlParameter pItemDescription = new SqlParameter("@ItemDescription", SqlDbType.NVarChar, -1);
                pItemDescription.Value = ItemDescription;
                command.SelectCommand.Parameters.Add(pItemDescription);

                SqlParameter pLoanAmount = new SqlParameter("@LoanAmount", SqlDbType.Money);
                pLoanAmount.Value = LoanAmount;
                command.SelectCommand.Parameters.Add(pLoanAmount);

                SqlParameter pLoanSourceID = new SqlParameter("@LoanSourceID", SqlDbType.BigInt);
                pLoanSourceID.Value = LoanSourceID;
                command.SelectCommand.Parameters.Add(pLoanSourceID);

                SqlParameter pIsClosure = new SqlParameter("@IsClosure", SqlDbType.Bit);
                pIsClosure.Value = IsClosure;
                command.SelectCommand.Parameters.Add(pIsClosure);

                SqlParameter pCreatedBy = new SqlParameter("@CreatedBy", SqlDbType.VarChar, 10);
                pCreatedBy.Value = CreatedBy;
                command.SelectCommand.Parameters.Add(pCreatedBy);

                command.Fill(RetDS);
                return RetDS;

            }
            catch (SqlException ex)
            {
                throw new Exception(String.Format("Error when trying to connect to" +
                    " {0}, Procedure {1}. Message: {2}", ex.Server, ex.Procedure, ex.Message));
                //return false;
            }
            // Always, always make sure that the connection is closed.
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

                conn = null;
            }
        }
        public DataTable DeleteLoan(string LoanNumber, string CreatedBy)
        {
            SqlConnection conn = GetSqlConnection();

            DataTable RetDS = new DataTable();
            try
            {
                conn.Open();
                SqlDataAdapter command = new SqlDataAdapter("iJewellery_Delete_Loan", conn);
                command.SelectCommand.CommandType = CommandType.StoredProcedure;

                SqlParameter pLoanNumber = new SqlParameter("@LoanNumber", SqlDbType.BigInt);
                pLoanNumber.Value = LoanNumber;
                command.SelectCommand.Parameters.Add(pLoanNumber);

                SqlParameter pCreatedBy = new SqlParameter("@CreatedBy", SqlDbType.VarChar, 20);
                pCreatedBy.Value = CreatedBy;
                command.SelectCommand.Parameters.Add(pCreatedBy);

                command.Fill(RetDS);
                return RetDS;
            }
            catch (SqlException ex)
            {
                throw new Exception(String.Format("Error when trying to connect to" +
                    " {0}, Procedure {1}. Message: {2}", ex.Server, ex.Procedure, ex.Message));
                //return false;
            }
            // Always, always make sure that the connection is closed.
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

                conn = null;


            }
        }
        public DataTable UpdateLoanClosure(string LoanNumber, DateTime ClosureDate, double ClosureAmount, string ClosureComments, string ClosureBy)
        {
            SqlConnection conn = GetSqlConnection();
            DataTable retDt = new DataTable();


            try
            {
                conn.Open();
                SqlDataAdapter command = new SqlDataAdapter("iJewellery_UPDATE_Loan_Closure", conn);
                command.SelectCommand.CommandType = CommandType.StoredProcedure;

                SqlParameter pLoanNumber = new SqlParameter("@LoanNumber", SqlDbType.BigInt);
                pLoanNumber.Value = LoanNumber;
                command.SelectCommand.Parameters.Add(pLoanNumber);

                SqlParameter pClosureDate = new SqlParameter("@ClosureDate", SqlDbType.DateTime);
                pClosureDate.Value = ClosureDate;
                command.SelectCommand.Parameters.Add(pClosureDate);

                SqlParameter pClosureAmount = new SqlParameter("@ClosureAmount", SqlDbType.Money);
                pClosureAmount.Value = ClosureAmount;
                command.SelectCommand.Parameters.Add(pClosureAmount);

                SqlParameter pClosureComments = new SqlParameter("@ClosureComments", SqlDbType.NVarChar, -1);
                pClosureComments.Value = ClosureComments;
                command.SelectCommand.Parameters.Add(pClosureComments);

                SqlParameter pClosureBy = new SqlParameter("@ClosureBy", SqlDbType.NVarChar, -1);
                pClosureBy.Value = ClosureBy;
                command.SelectCommand.Parameters.Add(pClosureBy);

                command.Fill(retDt);

                return retDt;
            }
            catch (SqlException ex)
            {
                throw new Exception(String.Format("Error when trying to connect to" +
                    " {0}, Procedure {1}. Message: {2}", ex.Server, ex.Procedure, ex.Message));
                //return false;
            }
            // Always, always make sure that the connection is closed.
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

                conn = null;


            }
        }
        public DataTable UpdateLoanSource(string LoanNumber, DateTime LoanSourceUpdateDate, long NewLoanSourceID, decimal NewLoanSourceAmount, string Description, string CreatedBy)
        {
            SqlConnection conn = GetSqlConnection();
            DataTable retDt = new DataTable();
            try
            {
                conn.Open();
                SqlDataAdapter command = new SqlDataAdapter("iJewellery_Update_LoanSourceUpdateLog", conn);
                command.SelectCommand.CommandType = CommandType.StoredProcedure;

                SqlParameter pLoanNumber = new SqlParameter("@LoanNumber", SqlDbType.BigInt);
                pLoanNumber.Value = LoanNumber;
                command.SelectCommand.Parameters.Add(pLoanNumber);

                SqlParameter pLoanSourceUpdateDate = new SqlParameter("@LoanSourceUpdateDate", SqlDbType.Date);
                pLoanSourceUpdateDate.Value = LoanSourceUpdateDate;
                command.SelectCommand.Parameters.Add(pLoanSourceUpdateDate);

                SqlParameter pNewLoanSourceID = new SqlParameter("@NewLoanSourceID", SqlDbType.Int);
                pNewLoanSourceID.Value = NewLoanSourceID;
                command.SelectCommand.Parameters.Add(pNewLoanSourceID);

                SqlParameter pNewLoanSourceAmount = new SqlParameter("@NewLoanSourceAmount", SqlDbType.Money);
                pNewLoanSourceAmount.Value = NewLoanSourceAmount;
                command.SelectCommand.Parameters.Add(pNewLoanSourceAmount);

                SqlParameter pDescription = new SqlParameter("@Description", SqlDbType.NVarChar, -1);
                pDescription.Value = Description;
                command.SelectCommand.Parameters.Add(pDescription);

                SqlParameter pCreatedBy = new SqlParameter("@CreatedBy", SqlDbType.VarChar, 10);
                pCreatedBy.Value = CreatedBy;
                command.SelectCommand.Parameters.Add(pCreatedBy);

                command.Fill(retDt);

                return retDt;
            }
            catch (SqlException ex)
            {
                throw new Exception(String.Format("Error when trying to connect to" +
                    " {0}, Procedure {1}. Message: {2}", ex.Server, ex.Procedure, ex.Message));
                //return false;
            }
            // Always, always make sure that the connection is closed.
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

                conn = null;


            }
        }
        public DataTable UpdatePartLoan(string LoanNumber, DateTime NewLoanDate, double NetPayableAmount, double AdditionalLoanAmount, string CreatedBy)
        {
            SqlConnection conn = GetSqlConnection();
            DataTable retDS = new DataTable();

            try
            {
                conn.Open();
                SqlDataAdapter command = new SqlDataAdapter("iJewellery_Update_PartLoan", conn);
                command.SelectCommand.CommandType = CommandType.StoredProcedure;

                SqlParameter pLoanNumber = new SqlParameter("@LoanNumber", SqlDbType.BigInt);
                pLoanNumber.Value = LoanNumber;
                command.SelectCommand.Parameters.Add(pLoanNumber);

                SqlParameter pNewLoanDate = new SqlParameter("@NewLoanDate", SqlDbType.DateTime);
                pNewLoanDate.Value = NewLoanDate;
                command.SelectCommand.Parameters.Add(pNewLoanDate);

                SqlParameter pNetPayableAmount = new SqlParameter("@NetPayableAmount", SqlDbType.Money);
                pNetPayableAmount.Value = NetPayableAmount;
                command.SelectCommand.Parameters.Add(pNetPayableAmount);

                SqlParameter pAdditionalLoanAmount = new SqlParameter("@AdditionalLoanAmount", SqlDbType.Money);
                pAdditionalLoanAmount.Value = AdditionalLoanAmount;
                command.SelectCommand.Parameters.Add(pAdditionalLoanAmount);

                SqlParameter pCreatedBy = new SqlParameter("@CreatedBy", SqlDbType.VarChar, 10);
                pCreatedBy.Value = CreatedBy;
                command.SelectCommand.Parameters.Add(pCreatedBy);

                command.Fill(retDS);

                return retDS;
            }
            catch (SqlException ex)
            {
                throw new Exception(String.Format("Error when trying to connect to" +
                    " {0}, Procedure {1}. Message: {2}", ex.Server, ex.Procedure, ex.Message));
                //return false;
            }
            // Always, always make sure that the connection is closed.
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

                conn = null;


            }
        }
        public DataTable GetLoanByNameSearchQuery(string Name)
        {

            SqlConnection conn = GetSqlConnection();
            DataTable dtVoidReason = new DataTable();
            try
            {
                conn.Open();
                string Query = " SELECT [LoanNumber],CONVERT(VARCHAR,[LoanDate]) [LoanDate], [Name], [Address], [Phone], [MetalType], [ItemName], [MetalWeight],"
                                + " [LoanAmount], Convert(nvarchar, mchoksi.fnNumberToWordsG(LoanAmount))+N' પુરા' LoanAmountInWords, [SourceName],CONVERT(VARCHAR, ClosureDate) ClosureDate,"
                                + " [ClosureAmount], [ClosureMonths] , [IsClosure], [LoanSourceID],ItemDescription"
                                + " FROM mchoksi.Loans   "
                                + " WHERE Name Like N'%" + Name + "%'"
                                + " ORDER BY LoanNumber DESC ";

                SqlDataAdapter command = new SqlDataAdapter(Query, conn);
                command.Fill(dtVoidReason);


            }
            catch (SqlException ex)
            {
                throw new Exception(String.Format("Error when trying to connect to" +
                    " {0}, Procedure {1}. Message: {2}", ex.Server, ex.Procedure, ex.Message));
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
                conn = null;
            }
            return dtVoidReason;

        }

        public DataTable GetLoanByLoanAmountGreaterThan(double LoanAmount, int LoanSourceID)
        {

            SqlConnection conn = GetSqlConnection();
            DataTable dtVoidReason = new DataTable();
            try
            {
                conn.Open();
                string Query = " SELECT [LoanNumber], [LoanDate], [Name], [Address], [Phone], [MetalType], [ItemName], [MetalWeight],"
                                  + " [LoanAmount], [SourceName], [ClosureAmount], [ClosureMonths] LoanTenure, [IsClosure], [LoanSourceID],ItemDescription  "
                                + " FROM mchoksi.Loans   "
                                + " WHERE IsClosure=0 AND LoanAmount >= " + LoanAmount + " AND LoanSourceID=" + LoanSourceID
                                + " ORDER BY LoanAmount DESC ";

                SqlDataAdapter command = new SqlDataAdapter(Query, conn);
                command.Fill(dtVoidReason);


            }
            catch (SqlException ex)
            {
                throw new Exception(String.Format("Error when trying to connect to" +
                    " {0}, Procedure {1}. Message: {2}", ex.Server, ex.Procedure, ex.Message));
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
                conn = null;
            }
            return dtVoidReason;

        }
        #endregion

        #region Customer
        public DataTable UpsertCustomer(int custId, string CustomerName, string CareOfCustomerName, long Phone, string AddressLine1
                                            , string AddressLine2, string Village, string CreatedBy, bool IsUpdate)
        {
            SqlConnection conn = GetSqlConnection(); // Assume GetSqlConnection() is defined elsewhere
            DataTable resultTable = new DataTable(); // To store RetCode and RetMsg

            try
            {
                conn.Open();
                SqlDataAdapter command = new SqlDataAdapter("iJewellery_Upsert_Customer", conn);
                command.SelectCommand.CommandType = CommandType.StoredProcedure;

                // Add parameters
                command.SelectCommand.Parameters.Add(new SqlParameter("@CustID", SqlDbType.Int)).Value = custId;
                command.SelectCommand.Parameters.Add(new SqlParameter("@CustomerName", SqlDbType.NVarChar, 255)).Value = CustomerName;
                command.SelectCommand.Parameters.Add(new SqlParameter("@CareOfCustomerName", SqlDbType.NVarChar, 255)).Value = CareOfCustomerName;
                command.SelectCommand.Parameters.Add(new SqlParameter("@Phone", SqlDbType.NChar, 10)).Value = Phone;
                command.SelectCommand.Parameters.Add(new SqlParameter("@AddressLine1", SqlDbType.NVarChar, 255)).Value = AddressLine1;
                command.SelectCommand.Parameters.Add(new SqlParameter("@AddressLine2", SqlDbType.NVarChar, 255)).Value = AddressLine2;
                command.SelectCommand.Parameters.Add(new SqlParameter("@Village", SqlDbType.NVarChar, 255)).Value = Village;
                command.SelectCommand.Parameters.Add(new SqlParameter("@CreatedBy", SqlDbType.NVarChar, 50)).Value = CreatedBy;
                command.SelectCommand.Parameters.Add(new SqlParameter("@IsUpdate", SqlDbType.Bit)).Value = IsUpdate;

                // Fill the DataTable with the stored procedure result
                command.Fill(resultTable);
                return resultTable;
            }
            catch (SqlException ex)
            {
                // Handle SQL exceptions
                DataTable errorTable = new DataTable();
                errorTable.Columns.Add("RetCode", typeof(int));
                errorTable.Columns.Add("RetMsg", typeof(string));

                DataRow errorRow = errorTable.NewRow();
                errorRow["RetCode"] = -1;
                errorRow["RetMsg"] = $"SQL Error: {ex.Message}";
                errorTable.Rows.Add(errorRow);

                return errorTable;
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }
        public DataTable GetAllCustomers_byMobile(string Phone)
        {
            SqlConnection conn = GetSqlConnection();
            DataTable dtItemType = new DataTable();

            try
            {
                conn.Open();
                SqlDataAdapter command = new SqlDataAdapter("ijewellery_GET_ALL_Customers_byMobile", conn);
                command.SelectCommand.CommandType = CommandType.StoredProcedure;

                SqlParameter pPhone = new SqlParameter("@Mobile", SqlDbType.VarChar);
                pPhone.Value = Phone;
                command.SelectCommand.Parameters.Add(pPhone);

                command.Fill(dtItemType);
                return dtItemType;
            }
            catch (SqlException ex)
            {
                throw new Exception(String.Format("Error when trying to connect to" +
                    " {0}, Procedure {1}. Message: {2}", ex.Server, ex.Procedure, ex.Message));
            }
            // Always, always make sure that the connection is closed.
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

                conn = null;
            }
        }
        public DataTable GetAllCustomers_byCustID(int CustID)
        {
            SqlConnection conn = GetSqlConnection();
            DataTable dtItemType = new DataTable();

            try
            {
                conn.Open();
                SqlDataAdapter command = new SqlDataAdapter("ijewellery_GET_ALL_Customers_byCustID", conn);
                command.SelectCommand.CommandType = CommandType.StoredProcedure;

                SqlParameter pPhone = new SqlParameter("@CustID", SqlDbType.Int);
                pPhone.Value = CustID;
                command.SelectCommand.Parameters.Add(pPhone);

                command.Fill(dtItemType);
                return dtItemType;
            }
            catch (SqlException ex)
            {
                throw new Exception(String.Format("Error when trying to connect to" +
                    " {0}, Procedure {1}. Message: {2}", ex.Server, ex.Procedure, ex.Message));
            }
            // Always, always make sure that the connection is closed.
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

                conn = null;
            }
        }
        public DataTable GetAllCustomers_byName(string Name)
        {
            SqlConnection conn = GetSqlConnection();
            DataTable dtItemType = new DataTable();

            try
            {
                conn.Open();
                SqlDataAdapter command = new SqlDataAdapter("ijewellery_GET_ALL_Customers_byName", conn);
                command.SelectCommand.CommandType = CommandType.StoredProcedure;

                SqlParameter pPhone = new SqlParameter("@Name", SqlDbType.NVarChar);
                pPhone.Value = Name;
                command.SelectCommand.Parameters.Add(pPhone);

                command.Fill(dtItemType);
                return dtItemType;
            }
            catch (SqlException ex)
            {
                throw new Exception(String.Format("Error when trying to connect to" +
                    " {0}, Procedure {1}. Message: {2}", ex.Server, ex.Procedure, ex.Message));
            }
            // Always, always make sure that the connection is closed.
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

                conn = null;
            }
        }
        public DataTable GetAllCustomers_byAddress(string Address)
        {
            SqlConnection conn = GetSqlConnection();
            DataTable dtItemType = new DataTable();

            try
            {
                conn.Open();
                SqlDataAdapter command = new SqlDataAdapter("ijewellery_GET_ALL_Customers_byAddress", conn);
                command.SelectCommand.CommandType = CommandType.StoredProcedure;

                SqlParameter pPhone = new SqlParameter("@Address", SqlDbType.NVarChar);
                pPhone.Value = Address;
                command.SelectCommand.Parameters.Add(pPhone);

                command.Fill(dtItemType);
                return dtItemType;
            }
            catch (SqlException ex)
            {
                throw new Exception(String.Format("Error when trying to connect to" +
                    " {0}, Procedure {1}. Message: {2}", ex.Server, ex.Procedure, ex.Message));
            }
            // Always, always make sure that the connection is closed.
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

                conn = null;
            }
        }
        public DataTable InsertCustomerLedger(int CustomerID, DateTime LedgerDate, decimal Credit, decimal Debit,
                                                string InvoiceNo, string Description, string CreatedBy)
        {
            SqlConnection conn = GetSqlConnection(); // Assume GetSqlConnection() is defined elsewhere
            DataTable resultTable = new DataTable(); // To store RetCode and RetMsg

            try
            {
                conn.Open();
                SqlDataAdapter command = new SqlDataAdapter("iJewellery_Insert_CustomerLedger", conn);
                command.SelectCommand.CommandType = CommandType.StoredProcedure;

                // Add parameters
                command.SelectCommand.Parameters.Add(new SqlParameter("@CustID", SqlDbType.Int)).Value = CustomerID;
                command.SelectCommand.Parameters.Add(new SqlParameter("@LedgerDate", SqlDbType.Date)).Value = LedgerDate;
                command.SelectCommand.Parameters.Add(new SqlParameter("@Credit", SqlDbType.Decimal)).Value = Credit;
                command.SelectCommand.Parameters.Add(new SqlParameter("@Debit", SqlDbType.Decimal)).Value = Debit;
                command.SelectCommand.Parameters.Add(new SqlParameter("@InvoiceNo", SqlDbType.NVarChar, 50)).Value = InvoiceNo;
                command.SelectCommand.Parameters.Add(new SqlParameter("@Description", SqlDbType.NVarChar, 255)).Value = Description;
                command.SelectCommand.Parameters.Add(new SqlParameter("@CreatedBy", SqlDbType.NVarChar, 50)).Value = CreatedBy;

                // Fill the DataTable with the stored procedure result
                command.Fill(resultTable);
                return resultTable;
            }
            catch (SqlException ex)
            {
                // Handle SQL exceptions
                DataTable errorTable = new DataTable();
                errorTable.Columns.Add("RetCode", typeof(int));
                errorTable.Columns.Add("RetMsg", typeof(string));

                DataRow errorRow = errorTable.NewRow();
                errorRow["RetCode"] = -1;
                errorRow["RetMsg"] = $"SQL Error: {ex.Message}";
                errorTable.Rows.Add(errorRow);

                return errorTable;
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }
        public DataTable GetAllCustomersLedger(int CustomerID)
        {
            SqlConnection conn = GetSqlConnection();
            DataTable dtItemType = new DataTable();

            try
            {
                conn.Open();
                SqlDataAdapter command = new SqlDataAdapter("ijewellery_GET_ALL_CustomerLedger", conn);
                command.SelectCommand.CommandType = CommandType.StoredProcedure;

                SqlParameter pPhone = new SqlParameter("@CustID", SqlDbType.BigInt);
                pPhone.Value = CustomerID;
                command.SelectCommand.Parameters.Add(pPhone);

                command.Fill(dtItemType);
                return dtItemType;
            }
            catch (SqlException ex)
            {
                throw new Exception(String.Format("Error when trying to connect to" +
                    " {0}, Procedure {1}. Message: {2}", ex.Server, ex.Procedure, ex.Message));
            }
            // Always, always make sure that the connection is closed.
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

                conn = null;
            }
        }



        #endregion

        #region OldJewellery

        public DataTable GetAllOldJewellery()
        {
            SqlConnection conn = GetSqlConnection();
            DataTable dtItemType = new DataTable();

            try
            {
                conn.Open();
                SqlDataAdapter command = new SqlDataAdapter("Ijewellery_GET_All_OldJewellery", conn);
                command.SelectCommand.CommandType = CommandType.StoredProcedure;

                command.Fill(dtItemType);
                return dtItemType;
            }
            catch (SqlException ex)
            {
                throw new Exception(String.Format("Error when trying to connect to" +
                    " {0}, Procedure {1}. Message: {2}", ex.Server, ex.Procedure, ex.Message));
            }
            // Always, always make sure that the connection is closed.
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

                conn = null;
            }
        }

        public DataTable InsertOldJewellery(DateTime PurchaseDate, string MetalType, double MetalRate, long ItemTypeID, double ItemWeight, double ItemPricePaid, string ItemDescription, string CreatedBy)
        {
            SqlConnection conn = GetSqlConnection();
            DataTable RetDS = new DataTable();
            try
            {
                conn.Open();
                SqlDataAdapter command = new SqlDataAdapter("iJewellery_Insert_OldJewellery", conn);
                command.SelectCommand.CommandType = CommandType.StoredProcedure;

                SqlParameter pLoanDate = new SqlParameter("@PurchaseDate", SqlDbType.DateTime);
                pLoanDate.Value = PurchaseDate;
                command.SelectCommand.Parameters.Add(pLoanDate);

                SqlParameter pMetalType = new SqlParameter("@MetalType", SqlDbType.Char, 10);
                pMetalType.Value = MetalType;
                command.SelectCommand.Parameters.Add(pMetalType);

                SqlParameter pMetalPrice = new SqlParameter("@MetalRate", SqlDbType.Money);
                pMetalPrice.Value = MetalRate;
                command.SelectCommand.Parameters.Add(pMetalPrice);

                SqlParameter pItemTypeID = new SqlParameter("@ItemTypeID", SqlDbType.BigInt);
                pItemTypeID.Value = ItemTypeID;
                command.SelectCommand.Parameters.Add(pItemTypeID);

                SqlParameter pItemWeight = new SqlParameter("@ItemWeight", SqlDbType.Decimal);
                pItemWeight.Value = ItemWeight;
                command.SelectCommand.Parameters.Add(pItemWeight);

                SqlParameter pItemPricePaid = new SqlParameter("@ItemPricePaid", SqlDbType.Money);
                pItemPricePaid.Value = ItemPricePaid;
                command.SelectCommand.Parameters.Add(pItemPricePaid);

                SqlParameter pItemDescription = new SqlParameter("@ItemDescription", SqlDbType.NVarChar, -1);
                pItemDescription.Value = ItemDescription;
                command.SelectCommand.Parameters.Add(pItemDescription);

                SqlParameter pCreatedBy = new SqlParameter("@CreatedBy", SqlDbType.VarChar, 10);
                pCreatedBy.Value = CreatedBy;
                command.SelectCommand.Parameters.Add(pCreatedBy);

                command.Fill(RetDS);
                return RetDS;

            }
            catch (SqlException ex)
            {
                throw new Exception(String.Format("Error when trying to connect to" +
                    " {0}, Procedure {1}. Message: {2}", ex.Server, ex.Procedure, ex.Message));
                //return false;
            }
            // Always, always make sure that the connection is closed.
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

                conn = null;
            }
        }

        #endregion

        #region ErrorLog

        public async Task LogApiCallToDb(string method, string url, string requestBody, string responseBody, int statusCode, long executionTimeMs, string userAgent, string clientIP, string exception)
        {
            using (SqlConnection conn = GetSqlConnection())
            using (SqlCommand cmd = new SqlCommand("usp_LogApiCall", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@HttpMethod", method);
                cmd.Parameters.AddWithValue("@RequestUrl", url);
                cmd.Parameters.AddWithValue("@RequestBody", requestBody ?? "");
                cmd.Parameters.AddWithValue("@ResponseBody", responseBody ?? "");
                cmd.Parameters.AddWithValue("@ResponseCode", statusCode);
                cmd.Parameters.AddWithValue("@ExecutionTimeMs", (int)executionTimeMs);
                cmd.Parameters.AddWithValue("@UserAgent", userAgent ?? "");
                cmd.Parameters.AddWithValue("@ClientIP", clientIP ?? "");
                cmd.Parameters.AddWithValue("@ExceptionMessage", (object)exception ?? DBNull.Value);

                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
        }

        public DataTable ExceptionLog(string CreatedBy, string ClientGUID, string ClientVisitGUID, string ErrorMessage, string ProcedureName)
        {
            SqlConnection conn = GetSqlConnection();
            DataTable dtErrorLogs = new DataTable();
            string MachineName = System.Environment.MachineName.ToString();
            ErrorMessage = ErrorMessage + " || MachineName: " + MachineName;
            try
            {
                conn.Open();
                SqlDataAdapter command = new SqlDataAdapter("ACS_PHY_ExceptionLog", conn);
                command.SelectCommand.CommandType = CommandType.StoredProcedure;

                SqlParameter pCreatedBy = new SqlParameter("@CreatedBy", SqlDbType.VarChar, 50);
                pCreatedBy.Value = CreatedBy;
                command.SelectCommand.Parameters.Add(pCreatedBy);

                SqlParameter pClientGUID = new SqlParameter("@ClientGUID", SqlDbType.VarChar, 50);
                pClientGUID.Value = ClientGUID;
                command.SelectCommand.Parameters.Add(pClientGUID);

                SqlParameter pVisitGUID = new SqlParameter("@ClientVisitGUID", SqlDbType.VarChar, 50);
                pVisitGUID.Value = ClientVisitGUID;
                command.SelectCommand.Parameters.Add(pVisitGUID);

                SqlParameter pErrorMessage = new SqlParameter("@ErrorMessage", SqlDbType.VarChar);
                pErrorMessage.Value = ErrorMessage;
                command.SelectCommand.Parameters.Add(pErrorMessage);

                SqlParameter pProcedureName = new SqlParameter("@ProcedureName", SqlDbType.VarChar);
                pProcedureName.Value = ProcedureName;
                command.SelectCommand.Parameters.Add(pProcedureName);

                command.Fill(dtErrorLogs);
                return dtErrorLogs;
            }
            catch (SqlException ex)
            {
                throw new Exception(String.Format("Error when trying to connect to" +
                    " {0}, Procedure {1}. Message: {2}", ex.Server, ex.Procedure, ex.Message));
            }
            // Always, always make sure that the connection is closed.
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

                conn = null;
            }
        }
        #endregion
    }

}



