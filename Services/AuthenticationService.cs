using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using GTWorldAPI.Models;
using GTWorldAPI.Utils;
using Microsoft.IdentityModel.Tokens;
using Microsoft.VisualBasic;
using Oracle.ManagedDataAccess.Client;

namespace GTWorldAPI.Services; 

public class AuthenticationService: IAuthentication {
    private readonly IDeviceService _deviceService;
    private readonly IGTWorldService _gtWorldService;
    private readonly IAccessToken _access;
    private readonly ILogger<AuthenticationService> Logger;
    private readonly IConfiguration _configuration;
    private readonly IEone _eone;
    
    public static string? Message { get; set; }
    public static int Code { get; set; }

    public AuthenticationService(IDeviceService deviceService, IGTWorldService igtWorldService,
        IAccessToken access, ILogger<AuthenticationService> logger, IConfiguration config, IEone eone) {
        _deviceService = deviceService;
        _gtWorldService = igtWorldService;
        _access = access;
        Logger = logger;
        _configuration = config;
        _eone = eone;
    }
    public string Login(object dto) {
        throw new NotImplementedException();
    }

    public string ValidateUser(string uid, string password, string devUID, bool ISGTWorld = false) {
        var oracleConnection = new OracleConnection(_configuration.GetConnectionString("Oracle"));
        string failedresp;
        string userstatus, resultcode;
        string decryuserid;
        string ret_val = null;
        var count = 0;
        string nubanacct;
        string acctbal, oraquery;
        var diffaccounts = string.Empty;
        var curcode = string.Empty;
        var ledcode = string.Empty;
        var sub_act = string.Empty;
        DataSet dset;
        DataTable dtacct;
        var delim = new[] { ' ' };
        string transtype;
        var amt1 = 0.0;
        var amt2 = 0.0;
        string cusname;
        string currency;
        string acct_type;
        var bvnNo = string.Empty;
        decryuserid = uid;// Secure.GTBDecrypt(uid);
        var bra_code = "";// uid.ToString().Substring(0, 3);
        var cus_num = "";// uid.ToString().Substring(3, 6);
        string[] fullkey;
        var sendlogin = string.Empty;
        var dtinfo = new DataTable();
        decryuserid = uid;// Secure.GTBDecrypt(uid);
        if (decryuserid.Trim().Length ==8) {
            decryuserid += "01";
        }

        if (decryuserid.Trim().Length == 10) {
            bra_code = decryuserid[..3];
            cus_num = decryuserid.Substring(3, 5);
        }
        var xmlstring = string.Empty;
        try {
            decryuserid = decryuserid.Replace(" ", "").Replace("_", "");
            xmlstring = "<RESPONSE>";
            var conn = new SqlConnection(_configuration.GetConnectionString("SQL"));
            if (conn.State != ConnectionState.Open) {
                conn.Open();
            }
          
            var comm = new SqlCommand("ProcUser_Updated", conn);
            comm.Parameters.AddWithValue("@UserID", decryuserid);
            comm.Parameters.AddWithValue("@userPassword", long.Parse(password));

            comm.CommandType = CommandType.StoredProcedure;
            var adpt = new SqlDataAdapter(comm);
            var ds = new DataSet();
            adpt.Fill(ds);
            var t = decryuserid.Trim().Length;
            
            if (ds.Tables[0].Rows.Count > 0) {
                var drt = (DataRow)ds.Tables[0].Rows[0];
                if (decryuserid.Trim().Length == 10) {
                    if (Strings.Len(decryuserid.Trim(delim)).ToString().Length == 10 && drt["user_flg"] == "M") {
                        xmlstring = xmlstring + "<CODE>1001</CODE>";
                        xmlstring = xmlstring + "<ERROR>" + "INVALID USERNAME OR PASSWORD" + "</ERROR>";
                        return xmlstring + "</RESPONSE>";
                    }
                }
                else {
                    if (Strings.Len(decryuserid.Trim(delim)).ToString().Length == 9 && drt["user_flg"] == "M") {
                        xmlstring = xmlstring + "<CODE>1001</CODE>";
                        xmlstring = xmlstring + "<ERROR>" + "INVALID USERNAME OR PASSWORD" + "</ERROR>";
                        return xmlstring + "</RESPONSE>";
                    }
                }

                if (drt["pwd"].ToString() == "0") {
                    var chkdev = _eone.GetForDeviceOnly(devUID, decryuserid,ISGTWorld);
                    if (ISGTWorld) {
                        if ((drt["DeviceIDGTWORLD"]) == DBNull.Value && (chkdev == 3)) {
                            xmlstring = "<RESPONSE>";
                            xmlstring = xmlstring + "<CODE>2000</CODE>";
                            xmlstring = xmlstring + "<Error>Please register device</Error>";
                            xmlstring = xmlstring + "</RESPONSE>";
                            return xmlstring;
                        }
                        else if ((drt["DeviceIDGTWORLD"]) == DBNull.Value && (chkdev == 2)) {
                            xmlstring = "<RESPONSE>";
                            xmlstring = xmlstring + "<CODE>2002</CODE>";
                            xmlstring = xmlstring + "<Error>Already profiled for another user</Error>";
                            xmlstring = xmlstring + "</RESPONSE>";
                            return xmlstring;
                        }
                        else if ((drt["DeviceIDGTWORLD"]) != DBNull.Value) {
                            if (chkdev == 2) {
                                xmlstring = "<RESPONSE>";
                                xmlstring = xmlstring + "<CODE>2002</CODE>";
                                xmlstring = xmlstring + "<Error>Already profiled for another user</Error>";
                                xmlstring = xmlstring + "</RESPONSE>";
                                return xmlstring;
                            }
                            if ((!drt["DeviceIDGTWORLD"].ToString().Trim().Equals(devUID.Trim())) && chkdev == 3) {
                                xmlstring = "<RESPONSE>";
                                xmlstring = xmlstring + "<CODE>2001</CODE>";
                                xmlstring = xmlstring + "<Error>Device mismatch, please switch device</Error>";
                                xmlstring = xmlstring + "</RESPONSE>";
                                return xmlstring;
                            }
                        }
                    }
                    else {
                        if ((drt["Device_UID"]) == DBNull.Value && (chkdev == 3)) {
                            xmlstring = "<RESPONSE>";
                            xmlstring = xmlstring + "<CODE>2000</CODE>";
                            xmlstring = xmlstring + "<Error>Please register device</Error>";
                            xmlstring = xmlstring + "</RESPONSE>";
                            return xmlstring;
                        }
                        else if ((drt["Device_UID"]) == DBNull.Value && (chkdev == 2)) {
                            xmlstring = "<RESPONSE>";
                            xmlstring = xmlstring + "<CODE>2002</CODE>";
                            xmlstring = xmlstring + "<Error>Already profiled for another user</Error>";
                            xmlstring = xmlstring + "</RESPONSE>";
                            return xmlstring;
                        }
                        else if ((drt["Device_UID"]) != DBNull.Value) {
                            if (chkdev == 2) {
                                xmlstring = "<RESPONSE>";
                                xmlstring += "<CODE>2002</CODE>";
                                xmlstring += "<Error>Already profiled for another user</Error>";
                                xmlstring += "</RESPONSE>";
                                return xmlstring;
                            }
                            if ((!drt["Device_UID"].ToString().Trim().Equals(devUID.Trim())) && chkdev == 3) {
                                xmlstring = "<RESPONSE>";
                                xmlstring += "<CODE>2001</CODE>";
                                xmlstring += "<Error>Device mismatch, please switch device</Error>";
                                xmlstring += "</RESPONSE>";
                                return xmlstring;
                            }
                        }
                    }
                }
                var pwdchagerequireddate = default(DateTime);
                var todaydate = DateTime.Now;
                double hrDiff = 0;

                var something = drt["pwd"].ToString();
                something = "1";

                if (something == "1") {
                    var pwdchagerequired = -1;
                    var daydiff = 0;
                    if ((!DBNull.Value.Equals(drt["PwdChangeRequiredDate"].ToString())) && 
                        (!string.IsNullOrEmpty(drt["PwdChangeRequiredDate"].ToString()))) {
                        pwdchagerequireddate = Convert.ToDateTime(drt["PwdChangeRequiredDate"]);
                        var td = todaydate.Subtract(pwdchagerequireddate);
                        daydiff = td.Days;
                        hrDiff = td.TotalHours;
                        pwdchagerequired = Convert.ToInt32(drt["PwdChangeRequired"].ToString());
                        if (pwdchagerequired.ToString().Trim().Equals("1") == true) {
                            if (!(hrDiff > 2)) {
                                xmlstring += "<PWD_FLAG>1</PWD_FLAG>";
                            }
                            else {
                                xmlstring += "<PWD_FLAG>1</PWD_FLAG>";
                            }
                        }
                    }

                    sendlogin = ds.Tables[0].Rows[0]["send_loginEmail"].ToString();
                    dtacct = _eone.GetAllAccounts_login(decryuserid);
                    if (dtacct == null) {
                        xmlstring += "<CODE>1001</CODE>";
                        xmlstring = xmlstring + "<ERROR>" + "No Profiled Accounts for this User" + "</ERROR>";
                        return xmlstring + "</RESPONSE>";
                    }
                    if (!(dtacct.Rows.Count > 0)) {
                        xmlstring += "<CODE>1001</CODE>";
                        xmlstring = xmlstring + "<ERROR>" + "Could Not Load Accounts" + "</ERROR>";
                        return xmlstring + "</RESPONSE>";
                    }

                    xmlstring += "<CODE>1000</CODE>";
                    xmlstring = xmlstring + "<USERID>" + drt["user_id"].ToString() + "</USERID>";
                    bvnNo = _eone.SelectUsersBvn(decryuserid);
                    xmlstring = xmlstring + "<BVN>" + bvnNo + "</BVN>";
                    xmlstring = xmlstring + "<INDEMNITY>" + drt["TransferIndemnityStatus"].ToString() + "</INDEMNITY>";
                    xmlstring = xmlstring + "<DEVICE_UID>" + drt["Device_UID"].ToString() + "</DEVICE_UID>";
                    xmlstring = xmlstring + "<USETOKEN>" + drt["UseToken"].ToString() + "</USETOKEN>";

                    xmlstring = xmlstring + "<ACCOUNTS>";
                    //  return xmlstring;

                    foreach (DataRow dr1 in dtacct.Rows) {
                        if (diffaccounts != string.Empty) {
                            //nubanacct = accountconv1.ConvertToNuban(dr1["cust_detail"].ToString());
                            diffaccounts = diffaccounts + ",'" + dr1["ACCOUNTFULLNAME"].ToString() + "'";
                            fullkey = dr1["ACCOUNTFULLNAME"].ToString().Split('/');
                            bra_code = fullkey[0].ToString() + "'";
                            curcode = curcode + ",'" + fullkey[2].ToString() + "'";
                            ledcode = ledcode + ",'" + fullkey[3].ToString() + "'";
                            sub_act = sub_act + ",'" + fullkey[4].ToString() + "'";
                        }
                        else {
                            diffaccounts = "'" + dr1["ACCOUNTFULLNAME"].ToString() + "'";
                            fullkey = dr1["ACCOUNTFULLNAME"].ToString().Replace("'", "").Split('/');
                            bra_code = "'" + fullkey[0].ToString() + "'";
                            cus_num = "'" + fullkey[1].ToString() + "'";
                            curcode = "'" + fullkey[2].ToString() + "'";
                            ledcode = "'" + fullkey[3].ToString() + "'";
                            sub_act = "'" + fullkey[4].ToString() + "'";
                        }
                    }

                    oraquery = "select a.bra_Code ||'/'|| a.cus_num ||'/' || a.cur_Code||'/' ||a.Led_Code||'/' ||a.sub_acct_code as FullAccountkey,get_mgrname(203,101999,1,11,0) as ACCT_MGR,nvl(m.map_acc_no,a.bra_Code ||'/'|| a.cus_num ||'/' || a.cur_Code||'/'";
                    oraquery += "||a.Led_Code||'/' ||a.sub_acct_code) as map_acc_no,to_char(navailbal(a.bra_Code,a.cus_num ,a.cur_Code,a.Led_Code, a.sub_acct_code ),'9,999,999,999.99') as Avail_Bal,";
                    oraquery += "get_name1(a.bra_Code,a.cus_num,a.cur_Code,a.Led_Code,a.sub_acct_code) cusname,";
                    oraquery += "  c.alt_Cur_Code,t.des_eng,a.las_tra_date,a.cle_bal,a.crnt_bal, decode(a.sta_code, 1, 'Active',2,'Closed',3,'Dormant',4,'Suspended',8,'Black Listed', 9,'Deleted')sta_code ";
                    oraquery += " from account a LEFT OUTER JOIN currency c  ON  a.cur_code=c.cur_code  LEFT OUTER JOIN chrt_act t   ON  a.led_code=t.led_code LEFT OUTER JOIN map_acct m ON m.bra_code=a.bra_code ";
                    oraquery = oraquery + " and m.cus_num=a.cus_num  and m.cur_code=a.cur_code and m.led_code =a.led_code and m.sub_acct_code=a.sub_acct_code Where a.sta_code in (1,3) and a.Bra_code IN (" + bra_code + ") AND a.Cus_Num IN (" + cus_num + ") ";
                    oraquery = oraquery + "  AND a.Cur_code IN (" + curcode + ") AND a.Led_Code IN (" + ledcode + ") AND a.Sub_Acct_Code IN (" + sub_act + ") and a.bra_Code ||'/'|| a.cus_num ||'/' || a.cur_Code||'/' ||a.Led_Code||'/' ";
                    oraquery = oraquery + "  ||a.sub_acct_code in (" + diffaccounts + ") order by a.bra_code,a.cus_num,a.cur_Code,a.led_code,a.sub_acct_code";

                    var command = new OracleCommand(oraquery, oracleConnection);
                    command.CommandType = CommandType.Text;
                    var oradpt = new OracleDataAdapter(command);
                    dset = new DataSet();
                    oradpt.Fill(dset);
                
                    if (dset.Tables[0].Rows.Count > 0) {
                        var drow = (DataRow)dset.Tables[0].Rows[0];

                        foreach (DataRow dr1 in dset.Tables[0].Rows) {
                            fullkey = dr1["FullAccountkey"].ToString().Split('/');
                            curcode = fullkey[2];
                            ledcode = fullkey[3];

                            if (curcode == "2" || curcode == "46" || curcode == "3") {
                                transtype = "FX";
                            }
                            else {
                                transtype = _eone.SelectAllowedTrans(fullkey[3].ToString());
                            }
                            if (curcode == "2" && (ledcode == "5005" || ledcode == "5012" || ledcode == "5006" || ledcode == "5008" || ledcode == "5003" || ledcode == "5009" || ledcode == "1")) {
                                transtype += ",O";
                            }
                            
                            xmlstring = xmlstring + "<ACCOUNT>";
                            //get current balance
                            xmlstring = xmlstring + "<NUMBER>" + dr1["map_acc_no"].ToString() + "</NUMBER>";
                            amt1 = Convert.ToDouble(dr1["crnt_bal"]);
                            amt1 = Math.Round(amt1, 2);
                            xmlstring = xmlstring + "<BOOKBALANCE>" + amt1.ToString("N").Replace(",", "") + "</BOOKBALANCE>";
                            //get available balance
                            amt2 = Convert.ToDouble(dr1["Avail_Bal"]);
                            amt2 = Math.Round(amt2, 2);
                            xmlstring = xmlstring + "<AVAILABLEBALANCE>" + amt2.ToString("N").Replace(",", "") + "</AVAILABLEBALANCE>";
                            //get CUS NAME
                            cusname = dr1["cusname"].ToString();
                            xmlstring = xmlstring + "<CUSNAME>" + cusname.ToString() + "</CUSNAME>";
                            //get ACCOUNT MANAGER NAME
                            var acctmg = dr1["ACCT_MGR"].ToString();
                            xmlstring = xmlstring + "<ACCTMGR>" + acctmg.ToString() + "</ACCTMGR>";
                            //get acct type
                            acct_type = dr1["des_eng"].ToString();
                            xmlstring = xmlstring + "<ACCOUNTTYPE>" + acct_type.ToString() + "</ACCOUNTTYPE>";
                            //get currency
                            currency = dr1["alt_Cur_Code"].ToString();
                            //  amt = Math.Round(amt, 2);
                            xmlstring = xmlstring + "<CURRENCY>" + currency.ToString() + "</CURRENCY>";
                            xmlstring = xmlstring + "<TRANS_TYPE>" + transtype + "</TRANS_TYPE>";

                            xmlstring += "</ACCOUNT>";
                        }
                        xmlstring += "</ACCOUNTS>";
                    }
                   
                    if (string.IsNullOrEmpty(drt["Reminder_question"].ToString()) ||
                        string.IsNullOrEmpty(drt["Reminder_Answer"].ToString()) ||
                        drt["Reminder_question"] == "NULL" ||
                        drt["Reminder_Answer"] == "NULL") {
                        xmlstring += "<SETREMINDER>1</SETREMINDER>";
                    }
                    
                    var mTokenID = string.Empty;
                    var intResetIndicator = 0;
                    mTokenID = "--";
                    #region Commented out | Library Missing
                    /* if (!string.IsNullOrEmpty(mTokenID))
                     {
                         if (s.ChkIfConfirmToken(Convert.ToInt64(decryuserid), mTokenID) == false)
                         {
                             xmlstring = xmlstring + "<CONFIRMTOKEN>No</CONFIRMTOKEN>";

                         }
                         else
                         {
                             if (drt["Terms_Conditions"].ToString() == "0")
                             {
                                 xmlstring = xmlstring + "<CONFIRMTOKEN>Yes</CONFIRMTOKEN>";

                             }
                         }

                     }*/
                    #endregion
                    xmlstring += "<CONFIRMTOKEN>No</CONFIRMTOKEN>";
                    //  return xmlstring;

                    intResetIndicator = _eone.GetTokenResetIndicator(Convert.ToInt64(decryuserid.Trim()));
                    xmlstring = intResetIndicator switch {
                        1 => xmlstring + "<CONFIRMTOKENRESET>1</CONFIRMTOKENRESET>",
                        -1 => xmlstring + "<ERROR>" +
                              "Sorry your token has been blocked; please contact GTConnect on +234-01-4480000, +234-08029002900  or +234-08039003900 for assistance." +
                              "</ERROR>",
                        _ => xmlstring
                    };
                    userstatus = _eone.ConfirmUserStatus(decryuserid);
                    resultcode = _eone.StatusResult(userstatus);

                    if (resultcode != "3" && resultcode != "0") {
                        //Token not activated or secret answer not set
                        failedresp = xmlstring + userstatus;
                        return failedresp + "</RESPONSE>";
                    }
                    else switch (resultcode) {
                        //Account has been blocked
                        case "3": {
                            var xml = "<RESPONSE>";
                            xml += "<CODE>1011</CODE>";
                            xml = xml + "<ERROR>" + "ACCOUNT HAS BEEN BLOCKED:  PLEASE CONTACT GTCONNECT ON +234-01-4480000, +234-08029002900  OR +234-08039003900 FOR ASSISTANCE" + "</ERROR>";
                            return xml + userstatus + "</RESPONSE>";
                        }
                        //Successul
                        case "0": {
                            _eone.ResetTryCount(decryuserid);

                            if (sendlogin == "1") {
                                _eone.SendLoginMail(decryuserid);
                            }
                            xmlstring = xmlstring + userstatus + "</RESPONSE>";
                            return xmlstring;
                        }
                    }
                }
                else {
                    _eone.PasswordTries(decryuserid);
                    xmlstring += "<CODE>1001</CODE>";
                    xmlstring = xmlstring + "<ERROR>" + "INVALID USERNAME OR PASSWORD" + "</ERROR>";
                }
            }
            else {
                _eone.PasswordTries(decryuserid);
                xmlstring += "<CODE>1001</CODE>";
                xmlstring = xmlstring + "<ERROR>" + "INVALID USERNAME OR PASSWORD" + "</ERROR>";
            }
        }
        catch (Exception ex) {
            xmlstring = "<RESPONSE><CODE>1010</CODE>";
            xmlstring += "<ERROR>An Error Occurred while Logging in, Please try again later</ERROR>";
            xmlstring += "</RESPONSE>";
        }
        return xmlstring;
    }

    public LoginProfile? LoginWithToken(LoginObject loginObject) {
        var userId = SecureUtil.DecryptText(loginObject.UserId);
        var password = SecureUtil.DecryptText(loginObject.Password);
        var phoneToken = SecureUtil.DecryptText(loginObject.PhoneToken);
        
        Logger.LogInformation("Received login request for {UserId}", userId);
        var accounts = new List<string>();
        var authenticated = ExecuteLoginProcedure("ProcUser_Updated",
            new [] {
                new SqlParameter("@UserId", SqlDbType.BigInt, 15) { Value = userId },
                new SqlParameter("@UserPassword", SqlDbType.BigInt, 15) { Value = password }
            });
        if (!authenticated) {
            Message = "User not authenticated, or is inactive";
            Code = 1001;
            return null;
        }
        var details = (DataTable) ExecuteProcedure("procCheckAccounts2",
            new[] {
                new SqlParameter("@UserId", userId)
            }, true);
        if (details.Rows.Count > 0) {
            accounts.AddRange(
                from DataRow row in details.Rows 
                let ac = row["AccountNo"].ToString() 
                select row["AccountNo"].ToString());
        }

        var profileDetails = GetProfileDetails(accounts);
        var token = UserJwtHandler(userId,
            userId, phoneToken);
        var profile = new LoginProfile {
            Profiles = profileDetails,
            Token = token
        };
        return profile;
    }

    private object ExecuteProcedure(string procedure, SqlParameter[]? parameters, bool table) {
        using var command = new SqlCommand {
            Connection = new SqlConnection(_configuration.GetConnectionString("SQL")),
            CommandText = procedure,
            CommandType = CommandType.StoredProcedure
        };
        if (parameters != null) {
            command.Parameters.AddRange(parameters);
        }

        try {
            if (command.Connection.State != ConnectionState.Open) {
                command.Connection.Open();
            }
        }
        catch (Exception e) {
            AppLogger.Log("Error connecting to the database: {e.Message}", "error", e);
            throw;
        }

        try {
            if (!table) {
                var reader = command.ExecuteReader();
                var result = new ArrayList();
                if (reader.Read()) {
                    for (var i = 0; i < reader.FieldCount; i++) {
                        result.Add(reader.GetValue(i));
                    }

                    return result;
                }
            }
            var tab = new DataTable();
            var adapter = new SqlDataAdapter(command);
            adapter.Fill(tab);
            return tab;
        }
        catch (Exception e) {
            AppLogger.Log($"Error executing the stored procedure: {e.Message}", "error", e);
            return null;
        }
        finally {
            command.Connection.Close();
        }
        return null;
    }
    
    private bool ExecuteLoginProcedure(string procedure, SqlParameter[]? parameters) {
        using var command = new SqlCommand {
            Connection = new SqlConnection(_configuration.GetConnectionString("SQL")),
            CommandText = procedure,
            CommandType = CommandType.StoredProcedure
        };
        if (parameters != null) {
            command.Parameters.AddRange(parameters);
        }

        try {
            if (command.Connection.State != ConnectionState.Open) {
                command.Connection.Open();
            }
        }
        catch (Exception e) {
            AppLogger.Log("Error connecting to the database: {e.Message}", "error", e);
            throw;
        }

        try {
            var reader = command.ExecuteReader();
            var isCorrect = false;
            var isActive = false;
            if (reader.HasRows) {
                while (reader.Read()) {
                    isCorrect = !reader.IsDBNull(3) && reader.GetInt32(3) == 1;
                    isActive = !reader.IsDBNull(4) && reader.GetValue(9).ToString().Equals("A");
                }
                return isCorrect && isActive;
            }
        }
        catch (Exception e) {
            AppLogger.Log($"Error executing the stored procedure: {e.Message}", "error", e);
            return false;
        }
        finally {
            command.Connection.Close();
        }
        return false;
    }

    private IEnumerable<Profile> GetProfileDetails(IEnumerable<string> accounts) {
        var profiles = new List<Profile>();
        string branch = string.Empty, number = string.Empty, ledger = string.Empty, subaccount = string.Empty;
        
        foreach (var account in accounts) {
            branch = account.Split('/')[0];
            number = account.Split('/')[1];
            ledger = account.Split('/')[3];
            subaccount = account.Split('/')[4];
            var query = @$"
            SELECT A.BRA_CODE || '/' || A.CUS_NUM || '/' || A.CUR_CODE || '/' || A.LED_CODE || '/' ||
                   A.SUB_ACCT_CODE                    AS ACCOUNT,
                   GET_MGRNAME({branch}, {number}, 1, {ledger}, {subaccount}) AS ACCT_MGR,
                   NVL(M.MAP_ACC_NO, A.BRA_CODE || '/' || A.CUS_NUM || '/' || A.CUR_CODE || '/' || A.LED_CODE || '/' ||
                                     A.SUB_ACCT_CODE) AS MAPPEDACCOUNT,
                   GET_NAME1(A.BRA_CODE, A.CUS_NUM, A.CUR_CODE, A.LED_CODE,
                             A.SUB_ACCT_CODE)            ACCOUNTNAME,
                   TO_CHAR(NAVAILBAL(A.BRA_CODE, A.CUS_NUM, A.CUR_CODE, A.LED_CODE, A.SUB_ACCT_CODE),
                           '9,999,999,999.99')        AS AVAILABLEBALANCE,
                   C.ALT_CUR_CODE,
                   T.DES_ENG,
                   A.LAS_TRA_DATE,
                   A.CLE_BAL                             BOOKBALANCE,
                   A.CRNT_BAL,
                   DECODE(A.STA_CODE, 1, 'ACTIVE', 2, 'CLOSED', 3, 'DORMANT', 4, 'SUSPENDED', 8, 'BLACK LISTED', 9,
                          'DELETED')                     STA_CODE
            FROM ACCOUNT A
                     LEFT OUTER JOIN CURRENCY C ON A.CUR_CODE = C.CUR_CODE
                     LEFT OUTER JOIN CHRT_ACT T ON A.LED_CODE = T.LED_CODE
                     LEFT OUTER JOIN MAP_ACCT M ON M.BRA_CODE = A.BRA_CODE AND M.CUS_NUM = A.CUS_NUM AND M.CUR_CODE = A.CUR_CODE AND
                                                   M.LED_CODE = A.LED_CODE AND M.SUB_ACCT_CODE = A.SUB_ACCT_CODE
            WHERE A.STA_CODE IN (1, 3)
              AND A.BRA_CODE IN ({branch})
              AND A.CUS_NUM IN ({number})
              AND A.CUR_CODE IN (1, 2, 3, 4)
              AND A.LED_CODE IN ({ledger})
              AND A.SUB_ACCT_CODE IN ({subaccount})
            ORDER BY A.BRA_CODE, A.CUS_NUM, A.CUR_CODE, A.LED_CODE, A.SUB_ACCT_CODE
            ";

            var conString = _configuration.GetConnectionString("Oracle");
            
            var command = new OracleCommand {
                Connection = new OracleConnection(conString),    
                CommandText = query,
                CommandType = CommandType.Text
            };
            
            try {
                try {
                    if (command.Connection.State != ConnectionState.Open) {
                        command.Connection.Open();
                    }
                }
                catch (Exception e) {
                    AppLogger.Log($"An error occurred while connecting to the database: {e.Message}", "error", e);
                }
                var reader = command.ExecuteReader();
                if (!reader.HasRows) return null;
                while (reader.Read()) {
                    profiles.Add(new Profile {
                        Account = reader.IsDBNull(0) ? "": reader.GetString(0),
                        MappedAccount = reader.IsDBNull(2) ? "": reader.GetString(2),
                        AccountName = reader.IsDBNull(3) ? "": reader.GetString(3),
                        AvailableBalance = reader.IsDBNull(4) ? "0.0" : reader.GetString(4).Trim(),
                        BookBalance = reader.IsDBNull(5) ? "0.0" : reader.GetString(5).Trim(),
                        AccountDescription = reader.IsDBNull(6) ? "": reader.GetString(6)
                    });
                }
            } catch (Exception e) {
                AppLogger.Log($"Error executing the stored procedure: {e.Message}", "error", e);
                return null;
            }
        }
        return profiles;
    }

    private string UserJwtHandler(string userId, string uniqueId, string mobilePhone) {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = new SymmetricSecurityKey("nZq4$%FSGKQmLl52oz24&z8y1!HrK%YKqxeI"u8.ToArray());
        var tokenDescriptor = new SecurityTokenDescriptor {
            Subject = new ClaimsIdentity(new[] {
                new Claim(ClaimTypes.Name, userId),
                new Claim(ClaimTypes.Sid, uniqueId),
                new Claim(ClaimTypes.Expiration,
                    DateTime.Now.AddMinutes(30).ToString(CultureInfo.InvariantCulture))
            }),
            Expires = DateTime.Now.AddMinutes(30),
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        };
        var token = tokenHandler.CreateToken(tokenDescriptor);
        var jwtToken = tokenHandler.WriteToken(token);
        return jwtToken;
    }
}