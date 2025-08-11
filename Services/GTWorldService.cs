using System.Data;
using System.Data.SqlClient;
using GTWorldAPI.Models;
using GTWorldAPI.Utils; 
using Oracle.ManagedDataAccess.Client;
using Serilog;
using ILogger = Microsoft.Extensions.Logging.ILogger;

namespace GTWorldAPI.Services; 

public class GTWorldService : IGTWorldService {
    
    private readonly ILogger<GTWorldService> Logger;
    private readonly IConfiguration Configuration;

    public GTWorldService(ILogger<GTWorldService> logger, IConfiguration config) {
        Logger = logger;
        Configuration = config;
    }
    
    public bool LogTransactions(string transType, string userId, string status, string transactionReq, string transactionRes,
        string amount = "", string secretAnswer = "", string appVersion = "") {
        if (string.IsNullOrEmpty(userId)) {
            return false;
        }
        if (userId.Trim().Length < 9) {
            userId = userId + "01";
        }
        try {
            if (Configuration.GetSection("UseElasticSearchLog").Value == "YES") {
                /*var dt = new GTWorldLog();
                if (secretAnswer.Equals("GAPSLITE")) {
                    dt = new GTWorldLog {
                        TransType = transType,
                        Channel = "GAPSLITE",
                        UserId = userId,
                        Status = status,
                        TransactionRequest = transactionReq,
                        TransactionResponse = transactionRes,
                        DateLogged = DateTime.Now,
                        Amount = amount,
                        AppVersion = appVersion
                    };
                }
                else {
                    dt = new GTWorldLog {
                        TransType = transType,
                        Channel = "GTWorld",
                        UserId = userId,
                        Status = status,
                        TransactionRequest = transactionReq,
                        TransactionResponse = transactionRes,
                        DateLogged = DateTime.Now,
                        Amount = amount,
                        AppVersion = appVersion
                    };
                }*/

                using var log = new LoggerConfiguration()
                    .ReadFrom.Settings(null)
                    .CreateLogger();
                //log.Information("Message {@LogObject}", dt);
                return true;
            }

            if (Configuration.GetSection("UseElasticSearchLog").Value == "BOTH") {
                /*using (var db = new GtworldDbContext()) {
                    var dt = new GTWorldLog();
                    if (secretAnswer.Equals("GAPSLITE")) {
                        dt = new GTWorldLog {
                            TransType = transType,
                            Channel = "GAPSLITE",
                            UserId = userId,
                            Status = status,
                            TransactionRequest = transactionReq,
                            TransactionResponse = transactionRes,
                            DateLogged = DateTime.Now,
                            Amount = amount,
                            AppVersion = appVersion
                        };
                    }
                    else {
                        dt = new GTWorldLog {
                            TransType = transType,
                            Channel = "GTWorld",
                            UserId = userId,
                            Status = status,
                            TransactionRequest = transactionReq,
                            TransactionResponse = transactionRes,
                            DateLogged = DateTime.Now,
                            Amount = amount,
                            AppVersion = appVersion
                        };
                    }
                    using (var log = new LoggerConfiguration()
                               .ReadFrom.Settings(null)
                               .CreateLogger()) {
                        log.Information("Message {@LogObject}", dt);
                    }
                    db.GTWorldLogs.Add(dt);
                    db.SaveChanges();
                    return true;
                }*/
            }

            /*using (var db = new GtworldDbContext()) {
                var dt = new GTWorldLog();
                if (secretAnswer.Equals("GAPSLITE")) {
                    dt = new GTWorldLog {
                        TransType = transType,
                        Channel = "GAPSLITE",
                        UserId = userId,
                        Status = status,
                        TransactionRequest = transactionReq,
                        TransactionResponse = transactionRes,
                        DateLogged = DateTime.Now,
                        Amount = amount,
                        AppVersion = appVersion
                    };
                }
                else {
                    dt = new GTWorldLog {
                        TransType = transType,
                        Channel = "GTWorld",
                        UserId = userId,
                        Status = status,
                        TransactionRequest = transactionReq,
                        TransactionResponse = transactionRes,
                        DateLogged = DateTime.Now,
                        Amount = amount,
                        AppVersion = appVersion
                    };
                }
                
                db.GTWorldLogs.Add(dt);
                db.SaveChanges();
                return true;
            }*/
        }
        catch (Exception ex) {
            Logger.LogInformation("Error {@Error}", ex);
            return false;
        }

        return true;
    }

    public async Task<Profile> GetCBSAccountDetails(string account) {
        account = account.Length switch {
            10 => await ConvertToBase(account),
            12 => await ConvertFromMSIDN(account),
            15 => FormatInternalAccount(account, false),
            _ => account
        };
        if (account.Length == 0 || account == null) return null;
        var details = new Profile();
        const string query = @"
            SELECT TO_CHAR(NAVAILBAL(A.BRA_CODE, A.CUS_NUM, A.CUR_CODE, A.LED_CODE, A.SUB_ACCT_CODE), '9,999,999,999.99') BALANCE,
                   A.BRA_CODE || '/' || A.CUS_NUM || '/' || A.CUR_CODE || '/' || A.LED_CODE || '/' || A.SUB_ACCT_CODE AS  ACCOUNT,
                   M.MAP_ACC_NO                                                                                           IBAN,
                   GET_NAME2(A.BRA_CODE, A.CUS_NUM, 0, 0, 0)                                                              NAME,
                   B.TEL_NUM                                                                                              TELEPHONE,
                   B.MOB_NUM                                                                                              MOBILE
            FROM ACCOUNT A
                     LEFT JOIN ADDRESS B
                               ON (A.BRA_CODE = B.BRA_CODE AND A.CUS_NUM = B.CUS_NUM)
                     LEFT JOIN MAP_ACCT M ON (A.BRA_CODE = M.BRA_CODE AND A.CUS_NUM = M.CUS_NUM AND A.CUR_CODE = M.CUR_CODE AND
                                              A.LED_CODE = M.LED_CODE AND M.SUB_ACCT_CODE = A.SUB_ACCT_CODE)
            WHERE A.BRA_CODE = :BRA
              AND A.CUS_NUM = :CUS
              AND A.CUR_CODE = :CUR
              AND A.LED_CODE = :LED
              AND A.SUB_ACCT_CODE = :SUB";
        await using var command = new OracleCommand {
            Connection = new OracleConnection(Configuration.GetConnectionString("Oracle")),
            CommandText = query,
            CommandType = CommandType.Text
        };

        try {
            command.Parameters.Add("BRA", account.Split('/')[0]);
            command.Parameters.Add("CUS", account.Split('/')[1]);
            command.Parameters.Add("CUR", account.Split('/')[2]);
            command.Parameters.Add("LED", account.Split('/')[3]);
            command.Parameters.Add("SUB", account.Split('/')[4]);
        }
        catch (IndexOutOfRangeException exc) {
            AppLogger.Log($"An exception occured while splitting the account into segments for account number: {account}", "warning", exc);
        }

        try {
            if (command.Connection.State == ConnectionState.Closed)
                await command.Connection.OpenAsync();
        }
        catch (Exception e) {
            AppLogger.Log($"GTWorldService.cs@180 - An error occured while trying to open a connection to Oracle DB {e.Message}", "info", null);
        }

        try {
            var reader = await command.ExecuteReaderAsync();
            if (!reader.HasRows) {
                return null;
            }

            while (await reader.ReadAsync()) {
                AppLogger.Log($"Verifier.cs@174 - Verifying account details on fail resolution {DateTimeOffset.Now:s}",
                    "info", null);
                details = new Profile {
                    Account = await reader.IsDBNullAsync("ACCOUNT") ? "" : reader.GetString("ACCOUNT"),
                    AccountName = await reader.IsDBNullAsync("NAME") ? "" : reader.GetString("NAME"),
                    MappedAccount = await reader.IsDBNullAsync("IBAN") ? "" : reader.GetString("IBAN"),
                    AvailableBalance = await reader.IsDBNullAsync("BALANCE") ? "" : reader.GetString("BALANCE").Trim(),
                };
                AppLogger.Log(
                    $"Verifier.cs@182 - Details returned from local CBS call {details.AccountName} - {details.Account}",
                    "info", null);
            }

            await reader.DisposeAsync();
            command.Connection.CloseAsync();

            return details;
        }
        catch (Exception e) {
            AppLogger.Log($"Verifier.cs@175 - An error occured while trying to read data from Oracle DB {e.Message}",
                "error", e);
            return null;
        }
        finally {
            await command.Connection.CloseAsync();
        }
    }
    private static string FormatInternalAccount(string account, bool isPosting) {
        var formattedAccount = string.Empty;
        try {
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
        catch (IndexOutOfRangeException ex) {
            AppLogger.Log($"An index-out-of-bound exception occured for account number {account} Review this", "warning", ex);
            return string.Empty;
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

    private async Task<string> ConvertToBase(string mappedAccount) {
        var account = string.Empty;
        if (mappedAccount.StartsWith("07"))
            return await ConvertFromMSIDN(mappedAccount);
        const string query = $@"SELECT M.BRA_CODE || '/' || M.CUS_NUM || '/' || M.CUR_CODE || '/' || M.LED_CODE || '/' || M.SUB_ACCT_CODE ACCOUNT FROM MAP_ACCT M 
                        WHERE M.MAP_ACC_NO = :ACC";
        var command = new OracleCommand {
            Connection = new OracleConnection(Configuration.GetConnectionString("Oracle")),
            CommandText = query,
            CommandType = CommandType.Text
        };

        command.Parameters.Add("ACC", mappedAccount);
        try {
            if (command.Connection.State == ConnectionState.Closed)
                await command.Connection.OpenAsync();
            var reader = await command.ExecuteReaderAsync();
            if (reader.HasRows) {
                while (await reader.ReadAsync()) {
                    account = await reader.IsDBNullAsync("ACCOUNT") ? "" : reader.GetString("ACCOUNT");
                }
            }
        }
        catch (Exception e) {
            AppLogger.Log($"An error occured while opening the connection to SQL Database {e.Message} - {e.InnerException.Message}", "info",null);
            return null;
        }

        return account;
    }

    private async Task<string> ConvertFromMSIDN(string msisdn) {
        var account = string.Empty;
        const string procedure = "PROC_MM_USERMSISDN";
        var command = new SqlCommand {
            Connection = new SqlConnection(Configuration.GetConnectionString("SQL")),
            CommandText = procedure,
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.AddWithValue("@msisdn", msisdn);
        if (command.Connection.State != ConnectionState.Open) {
            await command.Connection.OpenAsync();
        }

        try {
            var reader = await command.ExecuteReaderAsync();
            if (!reader.HasRows)
                return null;
            while (await reader.ReadAsync()) {
                account = await reader.IsDBNullAsync("returnVal") ? "" : reader.GetString("returnVal");
            }

            await reader.DisposeAsync();
        }
        catch (Exception e) {
            AppLogger.Log(
                $"An error occured while reading reading on Sql Server {e.Message} - {e.InnerException.Message}",
                "error", e);
        }

        finally {
            await command.Connection.CloseAsync();
        }

        return account;
    }
}