using System.Collections;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq.Expressions;
using System.Net.Mime;
using System.Text;
using System.Xml;
using System.Xml.XPath;
using GTWorldAPI.Models;
using GTWorldAPI.Utils; 
using Oracle.ManagedDataAccess.Client;

namespace GTWorldAPI.Services;

public class Eone : IEone {
    private ILogger<Eone> logger;
    private IConfiguration config;
    private readonly IPosting post;

    public Eone(ILogger<Eone> logger, IConfiguration config, IPosting posting) {
        this.logger = logger;
        this.config = config;
        post = posting;
    }

    public async Task<IEnumerable<object>> GetMOMOTransactions(string number) {
        var date = DateTime.Now.AddDays(-14).ToString("dd-MMM-yyyy");
        var transactions = new List<Transaction>();
        var query = $@"SELECT TO_CHAR(""DATE"", 'dd-Mon-yyyy') ""DATE"",
       NAME,
       ""TIME"",
       MSISDN,
       DESCRIPTION,
       AMOUNT,
       DEB_CRE_IND,
       ID,
       REMARKS
FROM (SELECT DISTINCT to_date(TO_CHAR(T.TRA_DATE, 'dd-Mon-yyyy'), 'dd-Mon-yyyy') AS              ""DATE"",
                      CASE
                          WHEN T.REMARKS LIKE '%USSD%' THEN SUBSTR(T.REMARKS, INSTR(T.REMARKS, '(') + 1,
                                                                   INSTR(T.REMARKS, ')', INSTR(T.REMARKS, '(') + 1) -
                                                                   INSTR(T.REMARKS, '(') - 1)
                          ELSE SUBSTR(T.REMARKS, 7, 10) END                      AS              NAME,
                      SUBSTR(T.UPD_TIME, 1, 2) || ':' || SUBSTR(T.UPD_TIME, 3, 2) || ':' ||
                      SUBSTR(T.UPD_TIME, 5, 2)                                                   TIME,
                      CASE
                          WHEN T.REMARKS LIKE '%USSD%' THEN SUBSTR(REGEXP_REPLACE(T.REMARKS, '[^[:digit:]]', ''), 1, 10)
                          ELSE SUBSTR(T.REMARKS, 5, 12) END                      AS              MSISDN,
                      B.DES_ENG                                                                  DESCRIPTION,
                      TO_CHAR(T.TRA_AMT, '9,999,999,999.99')                                     AMOUNT,
                      DECODE(T.DEB_CRE_IND, 1, 'Debit', 2, 'Credit')                             DEB_CRE_IND,
                      CASE
                          WHEN T.REMARKS LIKE '%GTB-%' THEN SUBSTR(T.REMARKS, 18, 10)
                          ELSE SUBSTR(REGEXP_REPLACE(T.REMARKS, '[^[:digit:]]', ''), 11, 15) END ID,
                      REMARKS
      FROM TRANSACT T
               LEFT JOIN TEXT_TAB B ON T.EXPL_CODE = B.TAB_ENT
      WHERE B.TAB_ID = 60
        AND (T.REMARKS LIKE '%USSD%' OR T.REMARKS LIKE '%GTB-250%')
        AND T.REMARKS NOT LIKE '%USSD Transfer:%'
        AND T.CUS_NUM = {number}
        AND T.TRA_DATE >= '{date}'
      UNION ALL
      SELECT DISTINCT to_date(TO_CHAR(T.TRA_DATE, 'dd-Mon-yyyy'), 'dd-Mon-yyyy') AS              ""DATE"",
                      CASE
                          WHEN T.REMARKS LIKE '%USSD%' THEN SUBSTR(T.REMARKS, INSTR(T.REMARKS, '(') + 1,
                                                                   INSTR(T.REMARKS, ')', INSTR(T.REMARKS, '(') + 1) -
                                                                   INSTR(T.REMARKS, '(') - 1)
                          ELSE SUBSTR(T.REMARKS, 7, 10) END                      AS              NAME,
                      SUBSTR(T.UPD_TIME, 1, 2) || ':' || SUBSTR(T.UPD_TIME, 3, 2) || ':' ||
                      SUBSTR(T.UPD_TIME, 5, 2)                                                   TIME,
                      CASE
                          WHEN T.REMARKS LIKE '%USSD%' THEN SUBSTR(REGEXP_REPLACE(T.REMARKS, '[^[:digit:]]', ''), 1, 10)
                          ELSE SUBSTR(T.REMARKS, 5, 12) END                      AS              MSISDN,
                      B.DES_ENG                                                                  DESCRIPTION,
                      TO_CHAR(T.TRA_AMT, '9,999,999,999.99')                                     AMOUNT,
                      DECODE(T.DEB_CRE_IND, 1, 'Debit', 2, 'Credit')                             DEB_CRE_IND,
                      CASE
                          WHEN T.REMARKS LIKE '%GTB-%' THEN SUBSTR(T.REMARKS, 18, 10)
                          ELSE SUBSTR(REGEXP_REPLACE(T.REMARKS, '[^[:digit:]]', ''), 11, 15) END ID,
                      REMARKS
      FROM BANKSYS.TELL_ACT T
               LEFT JOIN TEXT_TAB B ON T.EXPL_CODE = B.TAB_ENT
      WHERE B.TAB_ID = 60
        AND (T.REMARKS LIKE '%USSD%' OR T.REMARKS LIKE '%GTB-250%')
        AND T.REMARKS NOT LIKE '%USSD Transfer:%'
        AND T.CUS_NUM = {number}
      GROUP BY T.TRA_DATE, T.REMARKS, T.UPD_TIME, T.TRA_AMT, T.DEB_CRE_IND, B.DES_ENG, T.EXPL_CODE
      ORDER BY ""DATE"" DESC, TIME DESC)";
        var command = new OracleCommand {
            Connection = new OracleConnection(config.GetConnectionString("Oracle")),
            CommandText = query,
            CommandType = CommandType.Text
        };
        try {
            if (command.Connection.State != ConnectionState.Open) {
                await command.Connection.OpenAsync();
            }
        }
        catch (Exception e) {
            logger.LogError(e.Message);
            AppLogger.Log("An error occurred while initializing the connection to the database", "error", e);
        }

        DbDataReader reader = null;
        try {
            reader = await command.ExecuteReaderAsync();
        }
        catch (Exception e) {
            logger.LogError(e.Message);
            AppLogger.Log("An error occurred while executing the query", "error", e);
        }

        try {
            if (reader.HasRows) {
                while (reader.Read()) {
                    transactions.Add(new Transaction {
                        Date = reader.IsDBNull(0) ? "" : reader.GetString(0),
                        Name = reader.IsDBNull(1) ? "" : reader.GetString(1),
                        Time = reader.IsDBNull(2) ? "" : reader.GetString(2),
                        MSISDN = reader.IsDBNull(3) ? "" : reader.GetString(3),
                        Description = reader.IsDBNull(4) ? "" : reader.GetString(4),
                        Amount = reader.IsDBNull(5) ? 0.0 : double.Parse(reader.GetString(5).Trim()),
                        Type = reader.IsDBNull(6) ? "" : reader.GetString(6),
                        ID = reader.IsDBNull(7) ? "" : reader.GetString(7),
                        Remarks = reader.IsDBNull(8) ? "" : reader.GetString(8)
                    });
                }

                var groupedList = from t in transactions
                    group t by t.Date
                    into g
                    select new {
                        Date = g.Key,
                        Transactions = g.ToList()
                    };
                return groupedList;
            }
        }
        catch (Exception e) {
            logger.LogError(e.Message);
            AppLogger.Log("An error occurred while reading the result set", "error", e);
        }

        return null;
    }

    public async Task<Profile> GetProfileActualBalance(string number) {
        var profile = new Profile();
        number = number.Replace("/", "").Replace("-", "");

        var query = $@"
        SELECT A.BRA_CODE || '/' || A.CUS_NUM || '/' || A.CUR_CODE || '/' || A.LED_CODE || '/' || A.SUB_ACCT_CODE     ACCOUNT,
               MAP_ACC_NO                                                                                             MAPPEDACCOUNT,
               GET_NAME2(A.BRA_CODE, A.CUS_NUM, 0, 0, 0)                                                              NAME,
               GET_LEDNAME(A.LED_CODE)                                                                                DESCRIPTION,
               TO_CHAR(NAVAILBAL(A.BRA_CODE, A.CUS_NUM, A.CUR_CODE, A.LED_CODE, A.SUB_ACCT_CODE), '9,999,999,999.99') AVAILABLE,
               TO_CHAR(A.CRNT_BAL, '9,999,999,999.99')                                                                CURRENTBALANCE
        FROM ACCOUNT A
                 LEFT JOIN MAP_ACCT M ON (A.BRA_CODE = M.BRA_CODE AND A.CUS_NUM = M.CUS_NUM AND A.CUR_CODE = M.CUR_CODE AND
                                          A.LED_CODE = M.LED_CODE AND A.SUB_ACCT_CODE = M.SUB_ACCT_CODE)
        WHERE A.BRA_CODE = {number[..3]}
          AND A.CUS_NUM = {number.Substring(3, 6)}
          AND A.CUR_CODE = {number.Substring(9, 1)}
          AND A.LED_CODE = {number.Substring(10, 4)}
          AND A.SUB_ACCT_CODE = {number.Substring(14, 1)}";

        var command = new OracleCommand {
            Connection = new OracleConnection(config.GetConnectionString("Oracle")),
            CommandText = query,
            CommandType = CommandType.Text
        };
        try {
            if (command.Connection.State != ConnectionState.Open) {
                command.Connection.OpenAsync();
            }
        }
        catch (Exception e) {
            logger.LogError(e.Message);
            AppLogger.Log("An error occurred while initializing the connection to the database", "error", e);
        }

        OracleDataReader reader = null;
        try {
            reader = command.ExecuteReader();
        }
        catch (Exception e) {
            logger.LogError(e.Message);
            AppLogger.Log("An error occurred while executing the query", "error", e);
        }

        try {
            if (reader.HasRows) {
                while (reader.Read()) {
                    profile = new Profile {
                        Account = reader.IsDBNull(0) ? "" : reader.GetString(0),
                        MappedAccount = reader.IsDBNull(1) ? "" : reader.GetString(1),
                        AccountName = reader.IsDBNull(2) ? "" : reader.GetString(2),
                        AccountDescription = reader.IsDBNull(3) ? "" : reader.GetString(3),
                        AvailableBalance = reader.IsDBNull(4) ? "" : reader.GetString(4).Trim(),
                        BookBalance = reader.IsDBNull(5) ? "" : reader.GetString(5).Trim()
                    };
                }
            }
        }
        catch (Exception e) {
            logger.LogError(e.Message);
            AppLogger.Log("An error occurred while reading the result set", "error", e);
        }
        finally {
            command.Connection.Close();
        }

        return profile;
    }

    public Task<ProfileOperation> ProcessMobilePayment(string number, string amount, string type, string account, string remarks) {
        return type switch {
            "L" => GetSubscriber(number),
            "D" => MakePayment(amount, number, account, remarks),
            _ => null
        };
    }

    private async Task<ProfileOperation> MakePayment(string amount, string number, string account, string remarks) {
        var profile = await GetProfileActualBalance(account);
        if (profile == null) {
            return null;
        }
        
        var profileOperation = new ProfileOperation {
            Account = profile.Account,
            AccountDescription = profile.AccountDescription,
            AccountName = profile.AccountName,
            AvailableBalance = profile.AvailableBalance,
            BookBalance = profile.BookBalance,
            MappedAccount = profile.MappedAccount
        };
        var otherNames = string.Empty;
        try {
            otherNames = string.Join(" ", profile.AccountName.Split(" ")
                .Where(name => !name.Equals(profile.AccountName.Split(" ")[0]))
                .ToArray());
        } catch (Exception e) { Console.WriteLine($"An error occurred on the name handling {e.Message}"); }
        var transaction = new BaseTransaction {
            Debit = account,
            MSISDN = number,
            Amount = double.Parse(amount),
            Date = DateTimeOffset.Now.ToString("yyyy-MM-dd"),
            FirstName = profile.AccountName.Split(" ")[0],
            LastName = otherNames
        };
        var response = await UtilWS.MakeRequest('D', number, transaction);
        
        try {
            var reader = new XmlTextReader(new StringReader(response));
            while (reader.Read()) {
                var type = reader.NodeType;
                if (type == XmlNodeType.Element) {
                    switch (reader.Name) {
                        case "status":
                            reader.Read();
                            profileOperation.Status = reader.Value;
                            break;
                        case "financialtransactionid":
                            reader.Read();
                            profileOperation.OperationId = reader.Value;
                            break;
                    }
                }
            }

            return profileOperation;
        }
        catch (Exception e) {
            AppLogger.Log("An error occurred while reading the response" + e.Message, "error", e);
        }

        return profileOperation;
    }

    private async Task<ProfileOperation> GetSubscriber(string number) {
        var names = string.Empty;
        var status = string.Empty;
        var phoneNumber = string.Empty;

        number = number.StartsWith("25") ? number : $"25{number}";
        var response = await UtilWS.MakeRequest('L', number, null);
        logger.LogInformation(response);

        try {
            var reader = new XmlTextReader(new StringReader(response));
            while (reader.Read()) {
                var type = reader.NodeType;
                if (type == XmlNodeType.Element) {
                    switch (reader.Name) {
                        case "msisdn":
                            reader.Read();
                            phoneNumber = reader.Value;
                            break;
                        case "firstname":
                            reader.Read();
                            names = reader.Value;
                            break;
                        case "lastname":
                            reader.Read();
                            names = names + " " + reader.Value;
                            break;
                        case "status":
                            reader.Read();
                            status = reader.Value;
                            break;
                    }
                }
            }
        }
        catch (Exception e) {
            AppLogger.Log("An error occurred while reading the response" + e.Message, "error", e);
        }

        var profile = new ProfileOperation {
            Account = phoneNumber,
            AccountName = names,
            AccountDescription = status,
            AvailableBalance = "0",
            BookBalance = "0",
            MappedAccount = phoneNumber
        };

        return profile;
    }

    public int GetForDeviceOnly(string deviceid, string userid, bool ISGTWorld = false) {
        if (userid.Trim().Length == 8) {
            userid = userid + "01";
        }

        var functionReturnValue = -2;
        var e_OneConn2 = new SqlConnection(config.GetConnectionString("SQL"));
        SqlCommand comm = null;
        comm = ISGTWorld
            ? new SqlCommand("proc_CheckForDeviceGTWORLD", e_OneConn2)
            : new SqlCommand("proc_CheckForDeviceOnly", e_OneConn2);

        comm.Parameters.AddWithValue("@Dev_ID", deviceid);

        try {
            if (e_OneConn2.State == ConnectionState.Closed) {
                e_OneConn2.Open();
            }

            comm.CommandType = CommandType.StoredProcedure;
            var reader = comm.ExecuteReader();
            if (reader.HasRows == true) {
                reader.Read();
                functionReturnValue = reader["User_id"].ToString().Trim() == userid.Trim() ? 1 : 2;
            }
            else {
                #region To Auto-Register A Device

                comm.Dispose();
                if (e_OneConn2.State == ConnectionState.Open) {
                    e_OneConn2.Close();
                }

                comm = new SqlCommand("GR_ADD_DEV_USER_NEW", e_OneConn2);
                comm.Parameters.AddWithValue("@UserID", userid);
                comm.Parameters.AddWithValue("@DeviceID", deviceid);

                if (e_OneConn2.State == ConnectionState.Closed) {
                    e_OneConn2.Open();
                }

                comm.CommandType = CommandType.StoredProcedure;
                comm.ExecuteNonQuery();

                #endregion

                //functionReturnValue = 3;
                functionReturnValue = 1;
            }
        }
        catch (Exception ex) {
            functionReturnValue = -1;
        }
        finally {
            comm.Dispose();
            if (e_OneConn2.State == ConnectionState.Open) {
                e_OneConn2.Close();
            }
        }

        return functionReturnValue;
    }

    public DataTable GetAllAccounts_login(string userid) {
        SqlConnection conn;
        SqlCommand comm;
        var ds = new DataTable();
        SqlDataAdapter adpt;

        try {
            conn = new SqlConnection(config.GetConnectionString("SQL"));
            //open connetion
            if (conn.State != ConnectionState.Open) {
                conn.Open();
            }

            comm = new SqlCommand("ProcUserAccounts", conn);
            comm.Parameters.AddWithValue("@UserID", userid);
            comm.CommandType = CommandType.StoredProcedure;

            adpt = new SqlDataAdapter(comm);
            adpt.Fill(ds);

            if (ds.Rows.Count > 0) {
                return ds;
            }
            else {
                ds = null;
            }
        }
        catch (Exception ex) {
            logger.LogInformation(ex.Message + "; " + ex.Source + "; " + ex.StackTrace);
        }

        return ds;
    }

    public string SelectUsersBvn(string userid) {
        var conn = new SqlConnection(config.GetConnectionString("SQL"));
        var dt = new DataTable();
        var BvnNumber = string.Empty;
        string reminderanswer = null;

        try {
            var comm = new SqlCommand("select * from biometric(nolock) where customerID = @UserId", conn);
            if (userid.Trim().Length == 10) {
                comm.Parameters.Add("@UserId", SqlDbType.VarChar, 50).Value = userid.Trim().Substring(0, 10);
            }

            comm.CommandType = CommandType.Text;

            if (conn.State != ConnectionState.Open) {
                conn.Open();
            }

            var rdr = comm.ExecuteReader();

            if (rdr.HasRows) {
                rdr.Read();
                BvnNumber = rdr["bvn"].ToString();
            }
        }
        catch (Exception ex) {
            var exc = ex.Message;
            BvnNumber = string.Empty;
        }
        finally {
            if (conn.State == ConnectionState.Open) {
                conn.Close();
            }
        }

        return BvnNumber;
    }

    public string SelectAllowedTrans(string ledger) {
        var conn = new SqlConnection(config.GetConnectionString("SQL"));
        var dt = new DataTable();
        SqlDataAdapter adpt;
        var rdr = default(SqlDataReader);
        var allowedtrans = string.Empty;
        string branchname;
        string reminderanswer = null;

        try {
            var comm = new SqlCommand("select Allowedtransactions from ledgers(nolock) where led_code = @ledcode",
                conn);
            comm.Parameters.Add("@ledcode", SqlDbType.VarChar, 50).Value = ledger;

            comm.CommandType = CommandType.Text;
            if (conn.State != ConnectionState.Open) {
                conn.Open();
            }

            rdr = comm.ExecuteReader();
            if (rdr.HasRows) {
                rdr.Read();
                allowedtrans = rdr["Allowedtransactions"].ToString();
            }
        }
        catch (Exception ex) {
            var exc = ex.Message;
            config.GetConnectionString("An Error Has Occurred: " + ex.Message + "; " + ex.Source + "; " +
                                       ex.StackTrace);
        }
        finally {
            if (conn.State == ConnectionState.Open) {
                conn.Close();
                rdr.Dispose();
            }
        }

        return allowedtrans;
    }

    public int GetTokenResetIndicator(long pUserID) {
        var functionReturnValue = 0;
        var e_OneConn = new SqlConnection(config.GetConnectionString("SQL"));
        //Dim secure As New SecureData
        var cmdSQLselect = new SqlCommand();
        var drSQLselect = default(SqlDataReader);
        var resetIndicator = default(int);

        try {
            if (e_OneConn.State == ConnectionState.Closed) {
                e_OneConn.Open();
            }

            cmdSQLselect.Connection = e_OneConn;
            cmdSQLselect.CommandText = "SelectTokenResetIndicator";
            cmdSQLselect.CommandType = CommandType.StoredProcedure;
            cmdSQLselect.Parameters.AddWithValue("@UserID", pUserID);

            functionReturnValue = Convert.ToInt32(cmdSQLselect.ExecuteScalar());
        }
        catch (Exception ex) {
            functionReturnValue = -1;
            logger.LogInformation(ex.Message + ex.Source + ex.StackTrace);
        }
        finally {
            if (e_OneConn.State == ConnectionState.Open) {
                e_OneConn.Close();
            }
        }

        return functionReturnValue;
    }

    public string ConfirmUserStatus(string userid) {
        var conn = new SqlConnection(config.GetConnectionString("SQL"));
        string xml = null;
        string resultcode = null;

        try {
            var cmd = new SqlCommand("ConfirmStatus", conn);
            cmd.Parameters.AddWithValue("@UserID", userid);
            cmd.CommandType = CommandType.StoredProcedure;
            var adapter = new SqlDataAdapter(cmd);

            var ds = new DataSet();
            adapter.Fill(ds);

            var details = ds.Tables[0].Rows[0];
            if ((details["REMINDER_QUESTION"].ToString() == "") || (details["REMINDER_ANSWER"].ToString() == "")) {
                // xmlstring = "<RESPONSE>";
                //    xmlstring = "<STATUS>";
                xml = xml + "<STATUSCODE>1</STATUSCODE>";
                xml = xml + "<STATUSMESSAGE>" + " Réinitialiser votre question secrète et votre réponse secrète" +
                      "</STATUSMESSAGE>";
                //    xmlstring = xmlstring + "</STATUS>";
                //    xmlstring = xmlstring + "</RESPONSE>";
            }
            else if (details["Block"].ToString() == "1") {
                xml = xml + "<STATUSCODE>3</STATUSCODE>";
                xml = xml + "<STATUSMESSAGE>" + "Le compte a été bloqué. " + "</STATUSMESSAGE>";
            }

            else {
                xml = xml + "<STATUSCODE>0</STATUSCODE>";
                xml = xml + "<STATUSMESSAGE>" + "SUCCESS." + "</STATUSMESSAGE>";
            }
        }

        catch (Exception ex) {
            xml = xml + "<STATUSCODE>1010</STATUSCODE>";
            xml = xml + "<STATUSMESSAGE>" + ex.Message.Replace("'", "") + "</STATUSMESSAGE>";
        }

        return xml;
    }

    public string StatusResult(string xml) {
        var document = new XmlDocument();
        xml = "<RESPONSE>" + xml + "</RESPONSE>";
        document.LoadXml(xml);
        var navigator = document.CreateNavigator();

        var nodes = navigator.Select("/RESPONSE/STATUSCODE");
        nodes.MoveNext();
        var userStatus = nodes.Current.Value;
        return userStatus;
    }

    public void ResetTryCount(string userid) {
        var conn = new SqlConnection(config.GetConnectionString("SQL"));
        string xmlstring = null;
        string resultcode = null;

        try {
            conn = new SqlConnection(config.GetConnectionString("SQL"));
            //open connection
            if (conn.State != ConnectionState.Open) {
                conn.Open();
            }

            //ErrHandler.WriteError("Going to eone Db to call ResetTryCount at :" + DateTime.Now);
            var comm = new SqlCommand("ResetTryCount", conn);
            comm.Parameters.AddWithValue("@UserID", Convert.ToInt64(userid));
            comm.Parameters.AddWithValue("@Medium", "MB");
            // comm.Parameters.AddWithValue("@SecretAnswer", newAnswer);
            comm.CommandType = CommandType.StoredProcedure;
            comm.ExecuteNonQuery();
            //ErrHandler.WriteError("Back from eone Db to call ResetTryCount at :" + DateTime.Now);
            //close connection
            conn.Close();
        }
        catch (Exception ex) {
            var exception = ex.Message;
        }
    }

    public void SendLoginMail(string uid) {
        var connection = new OracleConnection(config.GetConnectionString("Oracle"));
        var bra_code = "";
        var cus_num = "";
        var name = string.Empty;
        string cusemail = null;
        string query = null;

        switch (uid.Trim().Length) {
            case 11:
                bra_code = uid.ToString().Substring(0, 3);
                cus_num = uid.ToString().Substring(3, 5);
                break;
            case 8:
                uid = uid + "01";
                bra_code = uid.Substring(0, 3);
                cus_num = uid.Substring(3, 6);
                break;
        }

        if (connection.State != ConnectionState.Open) {
            connection.Open();
        }

        query = "select get_name1(" + bra_code + ", " + cus_num +
                ", 0, 0, 0) cusname, email from address where bra_code = " + bra_code + " and cus_num = " + cus_num +
                "";
        var oracleCommand = new OracleCommand(query, connection);
        oracleCommand.CommandType = CommandType.Text;
        oracleCommand.Connection = connection;
        var reader = oracleCommand.ExecuteReader();
        if (reader.HasRows) {
            reader.Read();
            if (!reader.IsDBNull(1)) {
                name = reader["cusname"].ToString();
                cusemail = reader["email"].ToString();
                reader.Close();
            }
        }

        var resp = "";
        var msgString = ("Dear "
                         + name + (","
                                   + (Environment.NewLine + Environment.NewLine)));
        msgString = (msgString + ("MOBILE BANKING LOG IN CONFIRMATION"
                                  + (Environment.NewLine + Environment.NewLine)));
        msgString = (msgString + ("Please be informed that your mobile banking profile was accessed at "
                                  //+ (DateTime.Now.ToString("hh:mm:ss tt, MMMM dd, yyyy") + ("."
                                  + (DateTime.Now.ToString("hh:mm:ss tt, (\\G\\M\\T\\+\\1) MMMM dd, yyyy") + ("."
                                      + (Environment.NewLine + Environment.NewLine)))));
        msgString = (msgString +
                     ("If you did not log on to your mobile banking profile at the time detailed above, please call " +
                      ("GTCONNECT; our 24 hour interactive contact centre on: +234 700 GTCONNECT, +234 700 482666328, +234 1 " +
                       "4602013, " +
                       ("+234 80 3900 3900, +234 80 2900 2900 or send an email to e-fraudteam@gtbank.com immediately."
                        + (Environment.NewLine
                           + (Environment.NewLine + ("Thank you for banking with us."
                                                     + (Environment.NewLine
                                                        + (Environment.NewLine + "Guaranty Trust Bank")))))))));
        var email = new Email();
        email.SendEmail("ebusinessrw@gtbank.com", cusemail, "MOBILE BANKING LOG IN CONFIRMATION", msgString);
        connection.Close();
    }

    public void PasswordTries(string userid) {
        var conn = new SqlConnection(config.GetConnectionString("SQL"));
        SqlCommand cmd;
        DataSet ds;
        SqlDataAdapter adapter;
        string xmlstring = null;
        string resultcode = null;

        try {
            conn = new SqlConnection(config.GetConnectionString("SQL"));
            //ErrHandler.WriteError("Going to eone DB to call UpdateTriesUser at :" + DateTime.Now);
            //open connection
            if (conn.State != ConnectionState.Open) {
                conn.Open();
            }

            var comm = new SqlCommand("UpdateTriesUser", conn);
            comm.Parameters.AddWithValue("@UserID", Convert.ToInt64(userid));

            comm.CommandType = CommandType.StoredProcedure;
            comm.ExecuteNonQuery();
            conn.Close();
        }
        catch (Exception ex) {
            var exception = ex.Message;
        }
    }

    public async Task<object> GetTransactionDetails(string transId) {
        var query =
            $@"(SELECT TOP 10 RESTRANSID                                      IDENTIFIER,
               FORMAT(ENTRYDATE, 'MMM dd yyyy')                DATED,
               FORMAT(ENTRYDATE, 'HH:mm:ss')                   TIMED,
               CONCAT(RECEIVERFIRSTNAME, ' ', receiversurname) RECIPIENT,
               RECEIVER                                        MSISDN
 FROM [E_ONE].[DBO].[MM_MTN_AGENT] ENTRYDATE
 WHERE BANKTRANSACTIONDID LIKE '%{transId}%')
UNION ALL
(SELECT MMTRANSID                        IDENTIFIER,
        FORMAT(TRANSDATE, 'MMM dd yyyy') DATED,
        FORMAT(TRANSDATE, 'HH:mm:ss')    TIMED,
        CUSTOMERNAME                     RECIPIENT,
        MSISDN
 FROM [E_ONE].[DBO].[MM_TRANSACTION]
 WHERE MMTRANSID LIKE '%{transId}%')
UNION ALL
(SELECT MMTRANSID                        IDENTIFIER,
        FORMAT(TRANSDATE, 'MMM dd yyyy') DATED,
        FORMAT(TRANSDATE, 'HH:mm:ss')    TIMED,
        CUSTOMERNAME                     RECIPIENT,
        MSISDN
 FROM [E_ONE].[DBO].[MM_transactions]
 WHERE MMTRANSID LIKE '%{transId}%');";
        var command = new SqlCommand() {
            Connection = new SqlConnection(config.GetConnectionString("SQL")),
            CommandText = query.Replace(":ID", transId),
            CommandType = CommandType.Text
        };
        try {
            if (command.Connection.State != ConnectionState.Open) {
                await command.Connection.OpenAsync();
            }
        }
        catch (Exception e) {
            logger.LogError(e.Message);
            AppLogger.Log("An error occurred while initializing the connection to the database", "error", e);
        }

        DbDataReader reader = null;
        try {
            reader = await command.ExecuteReaderAsync();
        }
        catch (Exception e) {
            logger.LogError(e.Message);
            AppLogger.Log("An error occurred while executing the query", "error", e);
        }

        var details = new object();
        while (await reader.ReadAsync()) {
            details = new {
                identifier = reader.GetString("IDENTIFIER"),
                dated = reader.GetString("DATED"),
                timed = reader.GetString("TIMED"),
                recipient = reader.GetString("RECIPIENT"),
                msisdn = reader.GetString("MSISDN")
            };
        }

        command.Connection.CloseAsync();
        return details;
    }

    public async Task<List<Beneficiary>> GetSavedBeneficiaries(string customer) {
        customer = "206089";
        var beneficiaries = new List<Beneficiary>();
        var query = @$"SELECT BENENAME, BENEACCOUNT, BENEBANK
        FROM [e_one].[dbo].[IbankCustomerBeneficiary]
        WHERE CUSTOMERID LIKE '%{customer}%'";
        var command = new SqlCommand {
            Connection = new SqlConnection(config.GetConnectionString("SQL")),
            CommandText = query,
            CommandType = CommandType.Text
        };

        try {
            if (command.Connection.State != ConnectionState.Open)
                await command.Connection.OpenAsync();
            var commandReader = command.ExecuteReaderAsync();
            var reader = await commandReader;

            if (!reader.HasRows)
                return beneficiaries;
            while (reader.Read()) {
                beneficiaries.Add(new Beneficiary {
                    Name = await reader.IsDBNullAsync("BENENAME") ? "" : reader.GetString("BENENAME"),
                    Account = await reader.IsDBNullAsync("BENEACCOUNT") ? "" : reader.GetString("BENEACCOUNT"),
                    BankCode = await reader.IsDBNullAsync("BENEBANK") ? "" : reader.GetString("BENEBANK")
                });
            }

            return beneficiaries;
        }
        catch (Exception e) {
            AppLogger.Log(@$"An error occurred while getting beneficiary list for customer {customer}
            {e.Message}",
                "error", e);
        }

        finally {
            await command.Connection.CloseAsync();
        }

        return beneficiaries;
    }

    public async Task<Profile> GetInternalAccountFromMapped(string mappedAccount) {
        var profile = new Profile(mappedAccount);
        const string query =
            @$"SELECT A.BRA_CODE || '/' || A.CUS_NUM || '/' || A.CUR_CODE || '/' || A.LED_CODE || '/' || A.SUB_ACCT_CODE AS ACCOUNT,
       M.MAP_ACC_NO                                                                                          MAPPED,
       GET_NAME2(A.BRA_CODE, A.CUS_NUM, 0, 0, 0)                                                             ACCOUNTNAME,
       ''                                                                                                    DESCRIPTION,
       0                                                                                                     AVAILABLE,
       0                                                                                                     BOOK
FROM ACCOUNT A
         LEFT JOIN MAP_ACCT M ON (A.BRA_CODE = M.BRA_CODE AND A.CUS_NUM = M.CUS_NUM AND A.CUR_CODE = M.CUR_CODE AND
                                  A.LED_CODE = M.LED_CODE AND A.SUB_ACCT_CODE = M.SUB_ACCT_CODE)
WHERE M.MAP_ACC_NO = :mapped";
        var connection = new OracleConnection(config.GetConnectionString("Oracle"));
        var command = new OracleCommand {
            Connection = connection,
            CommandText = query,
            CommandType = CommandType.Text,
            Parameters = {
                new OracleParameter("mapped", mappedAccount)
            }
        };

        try {
            if (connection.State != ConnectionState.Open) {
                await connection.OpenAsync();
            }

            var readerAsync = command.ExecuteReaderAsync();
            var reader = await readerAsync;
            if (!reader.HasRows) return profile;

            while (await reader.ReadAsync()) {
                var account = await reader.IsDBNullAsync("ACCOUNT") ? "" : reader.GetString("ACCOUNT");
                var name = await reader.IsDBNullAsync("ACCOUNTNAME") ? "" : reader.GetString("ACCOUNTNAME");
                var description = await reader.IsDBNullAsync("DESCRIPTION") ? "" : reader.GetString("DESCRIPTION");

                profile.Account = account;
                profile.AccountName = name;
            }

            return profile;
        }
        catch (Exception e) {
            AppLogger.Log($"An error occurred while reading the mapped account from DB {e.Message}",
                "error", e);
        }

        return null;
    }

    public async Task<List<BanksData>> GetCommercialBanks() {
        var banks = new List<BanksData>();
        var command = new SqlCommand {
            Connection = new SqlConnection(config.GetConnectionString("SQL")),
            CommandText = $@"SELECT ABR_BAN ABBREVIATED, SWIFT_CODE CODE, LIB_BAN FULL_NAME
                            FROM BNRLIVE..CODE_BNR_BANQUE
                            WHERE ISSWIFTREGISTERED = 1",
            CommandType = CommandType.Text
        };

        try {
            if (command.Connection.State == ConnectionState.Closed) {
                await command.Connection.OpenAsync();
            }

            var rs = command.ExecuteReaderAsync();
            var reader = await rs;
            if (!reader.HasRows) {
                AppLogger.Log($"An error must have occurred while reading data",
                    "warn", null);
                return null;
            }

            while (await reader.ReadAsync()) {
                banks.Add(
                    new BanksData {
                        ShortName = await reader.IsDBNullAsync("ABBREVIATED")
                            ? ""
                            : reader
                                .GetString("ABBREVIATED"),
                        SwiftCode = await reader.IsDBNullAsync("CODE")
                            ? ""
                            : reader
                                .GetString("CODE"),
                        FullName = await reader.IsDBNullAsync("FULL_NAME")
                            ? ""
                            : reader
                                .GetString("FULL_NAME")
                    });
            }

            await reader.DisposeAsync();
        }
        catch (Exception e) {
            AppLogger.Log($"An error occurred while reading banks data from BNR Live",
                "error", e);
        }
        finally {
            command.Connection.CloseAsync();
        }

        return banks;
    }

    public async Task<Transaction> Transact(Transaction transaction) {
        var credit = FormatInternalAccount(transaction.Credit, true);
        var debit = FormatInternalAccount(transaction.Debit, true);
        if (transaction.Amount <= 0) {
            transaction.Status = CBSResponse.FAILED.ToString();
            transaction.Description = "The amount must be greater than zero";
            return transaction;
        }

        var status = await post.MakeTransaction(credit, debit, transaction.Type, transaction.Remarks,
            transaction.Amount);
        if (status.Equals("@ERR25@")) {
            //TODO Implement retry mechanism
        }

        transaction.Status = status switch {
            "@ERR7@" => CBSResponse.SUCCESSFUL.ToString(),
            "@ERR24@" => CBSResponse.FAILED.ToString(),
            "@ERR80@" => CBSResponse.PENDING.ToString(),
            "@ERR25@" => CBSResponse.RETRIABLE.ToString(),
            "@ERRCON" => CBSResponse.CONNECTION_DOWN.ToString(),
            _ => CBSResponse.UNKNOWN.ToString()
        };

        transaction.Description = ResponseStatusDescription(status);
        transaction.Response = status;
        transaction.Date = DateTimeOffset.Now.ToString("s");
        transaction.Time = DateTimeOffset.Now.TimeOfDay.ToString();
        transaction.Message = transaction.Description;
        return transaction;
    }

    private static string FormatInternalAccount(string account, bool isPosting) {
        var formattedAccount = string.Empty;
        if (account.Split('/').Length == 5) {
            formattedAccount = account;
        }
        else {
            formattedAccount = account.Trim().Length switch {
                15 => account[..3] + "/" + account.Substring(3, 6) + "/" + account.Substring(9, 1) + "/" +
                      account?.Substring(10, 4) + "/" + account.Substring(14, 1),
                16 => account[..3] + "/" + account.Substring(3, 6) + "/" + account.Substring(9, 1) + "/" +
                      account.Substring(10, 4) + "/" + account.Substring(14, 2),
                14 => account[..3] + "/" + account.Substring(3, 6) + "/" + account.Substring(9, 1) + "/" +
                      account.Substring(10, 3) + "/" + account.Substring(13, 1),
                _ => account[..3] + "/" + account.Substring(3, 6) + "/" + account.Substring(9, 1) + "/" +
                     account.Substring(10, 4) + "/" + account.Substring(14, 3)
            };
        }
        if (isPosting) {
            formattedAccount = string.Concat(
                formattedAccount.Trim()
                    .Split("/")[0].PadLeft(4, '0'),
                formattedAccount.Trim()
                    .Split("/")[1].PadLeft(7, '0'),
                formattedAccount.Trim()
                    .Split("/")[2].PadLeft(3, '0'),
                formattedAccount.Trim()
                    .Split("/")[3].PadLeft(4, '0'),
                formattedAccount.Trim()
                    .Split("/")[4].PadLeft(3, '0'));
        }

        return formattedAccount;
    }

    private static string ResponseStatusDescription(string returnStatus) {
        var response = returnStatus switch {
            "@ERR1@" => "Invalid Source Account",
            "@ERR2@" => "Source Account has restrictions",
            "@ERR3@" => "Invalid Target Account",
            "@ERR4@" => "Target Account has restrictions",
            "@ERR5@" => "Invalid Amount",
            "@ERR6@" => "Unknown Error: Transaction Unsuccessful!",
            "@ERR7@" => "Operation Successful!",
            "@ERR8@" => "Unknown Error: Transaction Unsuccessful!",
            "@ERR9@" => "Transfer cannot be Executed",
            "@ERR10@" => "Invalid Account",
            "@ERR11@" => "Invalid Password",
            "@ERR12@" => "Invalid Branch",
            "@ERR13@" => "Invalid Check Number!",
            "@ERR14@" => "Cheque Cashed",
            "@ERR15@" => "Invalid Sub Account",
            "@ERR16@" => "Invalid Customer number",
            "@ERR17@" => "Customer has no PBS Account",
            "@ERR18@" => "Request Already Exists",
            "@ERR19@" => "Request accepted for further processing",
            "@ERR20@" => "Accounts involved do not belong to the same branch",
            "@ERR21@" => "Accounts involved do not belong to the same customer",
            "@ERR22@" => "Accounts involved are not of the same currency",
            "@ERR23@" => "Transfer amount exceed account allowed transfer limit",
            "@ERR37@" => "Transfer amount exceed account allowed transfer limit",
            "@ERR24@" => "Transfer Amount exceeds Accounts available balance",
            "@ERR184@" => "Transfer Amount exceeds Accounts available balance",
            "@ERR25@" => "One of the Branches Involved is not on the network",
            "@ERR26@" => "No Data Retrieved",
            "@ERR27@" => "Not a checking Account",
            "@ERR28@" => "Source Account is Dormant",
            "@ERR29@" => "Target Account is Dormant",
            "@ERR30@" => "Source Account is Closed",
            "@ERR65@" => "Source or destination account is dormant",
            "@ERR-65@" => "Source or destination account is dormant",
            "@ERR31@" => "Source or Target Account is closed",
            "@ERR-33@" =>
                "Source or Target Account is closed or External Transactions are not allowed on Target Account",
            "@ERR32@" =>
                "External Transactions are not allowed on Source Account or Account is restricted for online transaction",
            "@ERR57@" => "Account is restricted for online transaction",
            "@ERR58@" => "Account is restricted for online transaction",
            "@ERR33@" => "Account is restricted for online transaction",
            "@ERR-58@" => "Account is restricted for online transaction",
            "@ERR60@" => "Transaction could not be completed, please try again later",
            "@ERR100@" => "Online transaction not allowed on account",
            "@ERR80@" =>
                "Sorry, your request can not be completed at this time\n as end-of-day process is currently running; please try later",
            "@ERR183@" => "Account cannot be Overdrawn",
            "@ERR173@" => "Insufficient available balance for transaction",
            "@ERR61@" => "Insufficient available balance for transaction",
            "@ERR34@" => "Insufficient available balance for transaction",
            "@ERR115@" => "Account does not exist",
            "@ERR" => "Your payment has been submitted for confirmation",
            _ => "An error occurred while treating the request, please try again later"
        };
        return response;
    }
}