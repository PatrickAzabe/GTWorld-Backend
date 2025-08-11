using System.Collections;
using System.Data;
using System.Data.SqlClient;
using GTWorldAPI.Models;
using GTWorldAPI.Utils; 
using Oracle.ManagedDataAccess.Client;

namespace GTWorldAPI.Services; 

public class IReport: IReporting {
    private readonly ILogger<IReport> Logger;
    private readonly IConfiguration config;

    public IReport(ILogger<IReport> logger, IConfiguration conf) {
        Logger = logger;
        config = conf;
    }

    public async Task<StatementProfile> MonthlyTransactionFetch(string account) {
        Logger.LogInformation($"Request for monthly report on account: {account}");
        account = account.Contains('/')
            ? account
            : string.Join('/', account[..3],
                account.Substring(3, 6), account.Substring(9, 1),
                account.Substring(10, 4), account.Substring(14, 1));
        
        var branch = account.Split('/')[0];
        var customer = account.Split('/')[1];
        var currency = account.Split('/')[2];
        var ledger = account.Split('/')[3];
        var subAccount = account.Split('/')[4];

        var monthStart = $"'01 {DateTime.Now.ToString("MMM")} {DateTime.Now.ToString("yyyy")}'";
        var today = $"'{DateTime.Now.ToString("dd MMM yyyy")}'";

        var (debs, creds) = await GetAccountMovementsOverview(branch, customer, currency, ledger, subAccount, monthStart, today);
        var movements = await GetPeriodicAccountMovements(branch, customer, currency, ledger, subAccount, monthStart, today);

        return new StatementProfile {
            Account = account,
            Debits = debs,
            Credits = creds,
            Movements = movements
        };
    }

    public async Task<GenericStatement> RetrieveStatementByDates(string account, string from, string to) {
        account = account.Contains('/')
            ? account
            : string.Join('/', account[..3],
                account.Substring(3, 6), account.Substring(9, 1),
                account.Substring(10, 4), account.Substring(14, 1));
        
        Logger.LogInformation($"From: {from} \n to: {to}");
        var branch = account.Split('/')[0];
        var customer = account.Split('/')[1];
        var currency = account.Split('/')[2];
        var ledger = account.Split('/')[3];
        var subAccount = account.Split('/')[4];
        
        var (debits, credits) = await GetAccountMovementsOverview(branch, customer, currency, ledger, 
            subAccount, $"'{from}'", $"'{to}'");

        var balances = await GetBalances(account, from, to);
        var transactions = await RetrieveTransactions(account, $"'{from}'", $"'{to}'");
        
        var groupedTransactions = from transaction in transactions
            group transaction by transaction.Date
            into g
            select new { date = g.Key, transactions = g.ToList() };
        
        return new GenericStatement {
            Balances = balances,
            Credits = credits,
            Debits = debits,
            QueriedTransactions = groupedTransactions
        };
    }

    private async Task<(Debits, Credits)> GetAccountMovementsOverview(string BRA, string CUS, string CCY, string LED,
        string SUB, string from = "", string to = "") {
        var movementPropsQuery = @$"
        SELECT COUNT(CASE WHEN DEB_CRE_IND = 1 THEN TRA_AMT ELSE NULL END)                            DEBIT_COUNT,
               COUNT(CASE WHEN DEB_CRE_IND = 2 THEN TRA_AMT ELSE NULL END)                            CREDIT_COUNT,
               TO_CHAR(SUM(CASE WHEN DEB_CRE_IND = 1 THEN TRA_AMT ELSE NULL END), '9,999,999,999') DEBIT_SUM,
               TO_CHAR(SUM(CASE WHEN DEB_CRE_IND = 2 THEN TRA_AMT ELSE NULL END)
                   , '9,999,999,999')                                                              CREDIT_SUM
        FROM TRANSACT T,
             TEXT_TAB E,
             BRANCH B
        WHERE T.EXPL_CODE = E.TAB_ENT(+)
          AND E.TAB_ID = 60
          AND T.ORIGT_BRA_CODE = B.BRA_CODE
          AND T.BRA_CODE = :BRA
          --AND (T.BRA_CODE = :BRA OR T.BRA_CODE IN (211, 212, 213, 214, 215, 216,
          --        217, 218, 219, 220, 221, 222, 223, 224, 226, 227, 228, 229))
          AND T.CUS_NUM = :CUS
          --AND (T.CUR_CODE = :CCY OR T.CUR_CODE IN (1, 2, 3, 4, 5, 6, 8, 9, 10))
          AND T.CUR_CODE = :CCY
          --AND (T.LED_CODE = :LED OR T.LED_CODE BETWEEN 5000 AND 5999)
          AND T.LED_CODE = :LED
          --AND (T.SUB_ACCT_CODE = :SUB OR T.SUB_ACCT_CODE BETWEEN 1 AND 11)
          AND T.SUB_ACCT_CODE = :SUB
          AND T.CAN_REA_CODE = 0
          AND T.TRA_DATE >= :START
          AND T.TRA_DATE <= :END
        ORDER BY T.TRA_DATE, T.TRA_SEQ1, T.TRA_SEQ2";

        movementPropsQuery = movementPropsQuery.Replace(":BRA", BRA)
            .Replace(":CUS", CUS)
            .Replace(":CCY", CCY)
            .Replace(":LED", LED)
            .Replace(":SUB", SUB)
            .Replace(":START", from)
            .Replace(":END", to);
        
        var connection = new OracleConnection(config.GetConnectionString("Oracle"));
        var command = new OracleCommand {
            Connection = connection,
            CommandText = movementPropsQuery,
            CommandType = CommandType.Text
        };

        if (connection.State == ConnectionState.Closed) {
            try {
                await connection.OpenAsync();
            }
            catch (Exception e) {
                Logger.LogCritical($"The connection could not be open due to {e.Message}");
                AppLogger.Log($"Error while opening connection to Oracle =>> {e.Message}", "error", e);
                throw e;
            }
        }

        var reader = await command.ExecuteReaderAsync();
        if (!reader.HasRows) { Logger.LogInformation($"The account did not yield any results"); }

        await reader.ReadAsync();
        
        var debits = new Debits {
            Value = await reader.IsDBNullAsync(2) ? "0.00" : reader.GetString(2).Trim(),
            Volume = await reader.IsDBNullAsync(0) ? "0.00" : reader.GetString(0).Trim()
        };

        var credits = new Credits {
            Value = await reader.IsDBNullAsync(3) ? "0.00" : reader.GetString(3).Trim(),
            Volume = await reader.IsDBNullAsync(1) ? "0.00" : reader.GetString(1).Trim()
        };

        try {
            await reader.DisposeAsync();
            await connection.CloseAsync();
        }
        catch {
        }

        return (debits, credits);
    }

    private async Task<List<TransactionMovements>> GetPeriodicAccountMovements(string BRA, string CUS, string CCY, string LED,
        string SUB, string from, string to) {
        var movements = new List<TransactionMovements>();
        var query = $@"
        SELECT TO_CHAR(T.VAL_DATE, 'dd-MON-yyyy')         VALUE_DATE,
               DECODE(DEB_CRE_IND, '1', 'DR', '2', 'CR')  FLAG,
               TRIM(TO_CHAR(T.TRA_AMT, '9,999,999,999,999')) AMOUNT,
               E.DES_ENG                                  DESCRIPTION,
               CASE
                   WHEN (REMARKS LIKE '%ben:%') THEN 'A2W IFO ' || SUBSTR(REMARKS, INSTR(REMARKS, ':', 1, 1) + 1, 10) || ' ' ||
                                                     SUBSTR(REMARKS, INSTR(REMARKS, '(', 1, 1) + 1,
                                                            (INSTR(REMARKS, ')', 1, 1) - 1) -
                                                            INSTR(REMARKS, '(', 1, 1))
                   WHEN REMARKS LIKE 'GTTWLT%' THEN 'A2W IFO ' || SUBSTR(REMARKS, 22, 12)
                   WHEN REMARKS LIKE 'GTB-25%' THEN 'W2A FROM ' || SUBSTR(REMARKS, 5, 12)
                   WHEN REMARKS LIKE 'M-Bank%TOP%' THEN 'PURCHASE OF AIRTIME ' || SUBSTR(REMARKS, 12, 16)
                   WHEN REMARKS LIKE '%CAT% from%' THEN UPPER(SUBSTR(REMARKS, INSTR(REMARKS, 'from', 1, 1), 25))
                   WHEN REMARKS LIKE 'USSD Transfer:EUGTB%'
                       THEN 'TSF IFO ' || (SUBSTR(REMARKS, INSTR(REMARKS, 'to', 1, 1) + 4, 20))
                   ELSE REMARKS END AS                    REMARKS
        FROM TRANSACT T
                 LEFT JOIN TEXT_TAB E ON T.EXPL_CODE = E.TAB_ENT
        WHERE E.TAB_ID = 60
          AND T.BRA_CODE = :BRA
          --AND (T.BRA_CODE = :BRA OR T.BRA_CODE IN (211, 212, 213, 214, 215, 216,
          --        217, 218, 219, 220, 221, 222, 223, 224, 226, 227, 228, 229))
          AND T.CUS_NUM = :CUS
          --AND (T.CUR_CODE = :CCY OR T.CUR_CODE IN (1, 2, 3, 4, 5, 6, 8, 9, 10))
          AND T.CUR_CODE = :CCY
          --AND (T.LED_CODE = :LED OR T.LED_CODE BETWEEN 5000 AND 5999)
          AND T.LED_CODE = :LED
          --AND (T.SUB_ACCT_CODE = :SUB OR T.SUB_ACCT_CODE BETWEEN 1 AND 11)
          AND T.SUB_ACCT_CODE = :SUB
          AND T.CAN_REA_CODE = 0
          AND T.TRA_DATE >= :START
          AND T.TRA_DATE <= :END
        ORDER BY T.TRA_DATE, T.TRA_SEQ1, T.TRA_SEQ2";
        query = query.Replace(":BRA", BRA)
            .Replace(":CUS", CUS)
            .Replace(":CCY", CCY)
            .Replace(":LED", LED)
            .Replace(":SUB", SUB)
            .Replace(":START", from)
            .Replace(":END", to);

        var connection = new OracleConnection(config.GetConnectionString("Oracle"));
        var command = new OracleCommand {
            Connection = connection,
            CommandText = query,
            CommandType = CommandType.Text
        };
        try {
            if (connection.State == ConnectionState.Closed) {
                try {
                    await connection.OpenAsync();
                }
                catch (Exception e) {
                    Logger.LogCritical($"Could not open connection to oracle due to {e.Message}");
                    AppLogger.Log($"An error occurred while opening a connection to oracle =>> {e.Message}", "error",
                        e);
                    throw e;
                }
            }

            var reader = await command.ExecuteReaderAsync();
            if (!reader.HasRows) {
                Logger.LogInformation(@$"The request: 
            {BRA} - {CUS} - {CCY} - {LED} - {SUB} for date {from} to {to}
            yielded an empty reader");
                return movements;
            }

            while (await reader.ReadAsync()) {
                movements.Add(new TransactionMovements {
                    ValueDate = await reader.IsDBNullAsync(0) ? "" : reader.GetString(0),
                    Flag = await reader.IsDBNullAsync(1) ? "" : reader.GetString(1),
                    Amount = await reader.IsDBNullAsync(2) ? "0.00" : reader.GetString(2),
                    Description = await reader.IsDBNullAsync(3) ? "" : reader.GetString(3),
                    Remarks = await reader.IsDBNullAsync(4) ? "NARRATIVE" : reader.GetString(4)
                });
            }

            await reader.DisposeAsync();
        }
        catch (Exception e) {
            Logger.LogError($"An error occurred during execution: {e.Message}");
            AppLogger.Log($"This error occurred while treating the request: {e.Message}", "error", e);
            await connection.CloseAsync();
            return movements;
        }
        finally {
            await connection.CloseAsync();
        }
        return movements;
    }

    private async Task<Balances> GetBalances(string account, string from, string to) {
        var opening = new Balances.Opening();
        var closing = new Balances.Closing();

        account = account.Contains('/')
            ? account
            : string.Join('/', account[..3],
                account.Substring(3, 6), account.Substring(9, 1),
                account.Substring(10, 4), account.Substring(14, 1));
        
        var branch = account.Split('/')[0];
        var customer = account.Split('/')[1];
        var currency = account.Split('/')[2];
        var ledger = account.Split('/')[3];
        var subAccount = account.Split('/')[4];

        var newDate = DateTime.Parse(from).AddDays(-1).ToString("dd MMM yyyy");
        var connection = new OracleConnection(config.GetConnectionString("Oracle"));
        var opCommand = new OracleCommand {
            Connection = connection,
            CommandText = $@"SELECT TRIM(TO_CHAR(GETOPNBAL6({branch}, {customer}, 
            {currency}, {ledger}, {subAccount}, '{newDate}'), '9,999,999,999')) BALANCE FROM DUAL",
            CommandType = CommandType.Text
        };

        try {
            if (connection.State == ConnectionState.Closed) {
                connection.Open();
            }

            var reader = await opCommand.ExecuteReaderAsync();
            if (!reader.HasRows) {
                opening = new Balances.Opening { Date = newDate, Balance = "0.00" };
            }

            await reader.ReadAsync();
            opening = new Balances.Opening {
                Date = DateTime.Parse(from).ToString("MMMM d, yyyy"),
                Balance = await reader.IsDBNullAsync(0)
                    ? "0.00"
                    : reader.GetString(0)
            };
            await reader.DisposeAsync();

            var closCommand = new OracleCommand {
                Connection = connection,
                CommandText = $@"SELECT TRIM(TO_CHAR(GETOPNBAL6({branch}, {customer}, 
            {currency}, {ledger}, {subAccount}, '{DateTime.Parse(to)
                .ToString("dd MMM yyyy")}'), '9,999,999,999')) BALANCE FROM DUAL",
                CommandType = CommandType.Text
            };

            try {
                if (connection.State == ConnectionState.Closed) {
                    connection.Open();
                }

                var read = await closCommand.ExecuteReaderAsync();
                if (!read.HasRows) {
                    closing = new Balances.Closing { Date = to, Balance = "0.00" };
                }

                await read.ReadAsync();
                closing = new Balances.Closing {
                    Date = DateTime.Parse(to).ToString("MMMM d, yyyy"),
                    Balance = await read.IsDBNullAsync(0) ? "0.00" : read.GetString(0)
                };
            }
            catch (Exception e) {
                Logger.LogError($"An error occurred while treating the request: {e.Message}");
                AppLogger.Log($"Error while in IReport.cs {e.Message} -> {e.Source}", "error", e);
            }

            finally {
                await connection.CloseAsync();
            }

            return new Balances {
                OpeningBalance = opening,
                ClosingBalance = closing
            };
        }
        catch (Exception e) {
            Logger.LogError($"An error occurred while executing the request: {e.Message}");
        }

        return new Balances {
            OpeningBalance = new Balances.Opening {
                Date = DateTime.Parse(from).AddDays(-1).ToString("MMMM d, yyyy"),
                Balance = "0.00"
            },
            ClosingBalance = new Balances.Closing {
                Date = DateTime.Parse(to).ToString("MMMM d, yyyy"),
                Balance = "0.00"
            }
        };
    }
    private async Task<IEnumerable<GenericTransaction>> RetrieveTransactions (string account, string from, string to) {
        var transactions = new List<GenericTransaction>();
        account = account.Contains('/')
            ? account
            : string.Join('/', account[..3],
                account.Substring(3, 6), account.Substring(9, 1),
                account.Substring(10, 4), account.Substring(14, 1));
        
        var BRA = account.Split('/')[0];
        var CUS = account.Split('/')[1];
        var CCY = account.Split('/')[2];
        var LED = account.Split('/')[3];
        var SUB = account.Split('/')[4];
        var query = $@"
        SELECT DISTINCT TRIM(REPLACE(TO_CHAR(T.TRA_DATE, 'dd Month YYYY'), '  ', ' '))                          TRA_DATE,
                        TRIM(REPLACE(TO_CHAR(T.VAL_DATE, 'dd Month YYYY'), '  ', ' '))                          VAL_DATE,
                        T.ORIGT_BRA_CODE || T.TRA_SEQ1 || T.TRA_SEQ2 || T.ORIGT_TRA_SEQ1 || T.ORIGT_TRA_SEQ2 AS REFERENCE,
                        DECODE(T.DEB_CRE_IND, 1, TRIM(TO_CHAR(T.TRA_AMT, '9,999,999,999,999')), 2, '')       AS DEBIT,
                        DECODE(T.DEB_CRE_IND, 1, '', 2, TRIM(TO_CHAR(T.TRA_AMT, '9,999,999,999,999')))       AS CREDIT,
                        TRIM(TO_CHAR(T.CRNT_BAL, '9,999,999,999,999'))                                       AS BALANCE,
                        B.DES_ENG                                                                            AS ORIG_BRA,
                        UPPER(E.DES_ENG)                                                                        DESCRIPTION,
                        CASE
                            WHEN (REMARKS LIKE '%ben:%') THEN 'A2W IFO ' ||
                                                              SUBSTR(REMARKS, INSTR(REMARKS, ':', 1, 1) + 1, 10) || ' ' ||
                                                              SUBSTR(REMARKS, INSTR(REMARKS, '(', 1, 1) + 1,
                                                                     (INSTR(REMARKS, ')', 1, 1) - 1) -
                                                                     INSTR(REMARKS, '(', 1, 1))
                            WHEN REMARKS LIKE 'GTTWLT%' THEN 'A2W IFO ' || SUBSTR(REMARKS, 22, 12)
                            WHEN REMARKS LIKE 'GTB-25%' THEN 'W2A FROM ' || SUBSTR(REMARKS, 5, 12)
                            WHEN REMARKS LIKE 'M-Bank%TOP%' THEN 'PURCHASE OF AIRTIME ' || SUBSTR(REMARKS, 12, 16)
                            WHEN REMARKS LIKE '%CAT% from%' THEN UPPER(SUBSTR(REMARKS, INSTR(REMARKS, 'from', 1, 1), 25))
                            WHEN REMARKS LIKE 'USSD Transfer:EUGTB%'
                                THEN 'TSF IFO ' || (SUBSTR(REMARKS, INSTR(REMARKS, 'to', 1, 1) + 4, 20))
                            ELSE REMARKS END                                                                 AS REMARKS,
                        t.TRA_DATE
        FROM TRANSACT T
                 LEFT JOIN TEXT_TAB E ON T.EXPL_CODE = E.TAB_ENT
                 LEFT JOIN BRANCH B ON T.ORIGT_BRA_CODE = B.BRA_CODE
        WHERE E.TAB_ID = 60
          AND T.BRA_CODE = :BRA
          AND T.CUS_NUM = :CUS
          AND T.CUR_CODE = :CCY
          AND T.LED_CODE = :LED
          AND T.SUB_ACCT_CODE = :SUB
          AND T.CAN_REA_CODE = 0
          AND T.TRA_DATE >= :FROM
          AND T.TRA_DATE <= :TO
        ORDER BY T.TRA_DATE";
        
        query = query.Replace(":BRA", BRA)
            .Replace(":CUS", CUS)
            .Replace(":CCY", CCY)
            .Replace(":LED", LED)
            .Replace(":SUB", SUB)
            .Replace(":FROM", from)
            .Replace(":TO", to);

        var connection = new OracleConnection(config.GetConnectionString("Oracle"));
        var command = new OracleCommand {
            Connection = connection,
            CommandText = query,
            CommandType = CommandType.Text
        };
        
        try {
            if (connection.State == ConnectionState.Closed) {
                await connection.OpenAsync();
            }

            var reader = await command.ExecuteReaderAsync();
            if (!reader.HasRows) return null;
            while (await reader.ReadAsync()) {
                var isDebit = await reader.IsDBNullAsync("CREDIT");
                var date = await reader.IsDBNullAsync("VAL_DATE") ? "" : reader.GetString("VAL_DATE");
                var reference = await reader.IsDBNullAsync("REFERENCE") ? "" : reader.GetString("REFERENCE");
                var credit = await reader.IsDBNullAsync("CREDIT") ? "" : reader.GetString("CREDIT");
                var debit = await reader.IsDBNullAsync("DEBIT") ? "" : reader.GetString("DEBIT");
                var balance = await reader.IsDBNullAsync("BALANCE") ? "" : reader.GetString("BALANCE");
                var branch = await reader.IsDBNullAsync("ORIG_BRA") ? "" : reader.GetString("ORIG_BRA");
                var description = await reader.IsDBNullAsync("DESCRIPTION") ? "" : reader.GetString("DESCRIPTION");
                var remarks = await reader.IsDBNullAsync("REMARKS") ? "" : reader.GetString("REMARKS");

                transactions.Add(new GenericTransaction {
                    IsDebit = isDebit,
                    Date = date,
                    Reference = reference,
                    Credit = credit,
                    Debit = debit,
                    Balance = balance,
                    OriginBranch = branch,
                    Description = description,
                    Remarks = remarks
                });
            }
        }
        catch (Exception e) {
            Logger.LogError($"Error while reading or executing request {e.Message}");
            AppLogger.Log($"Error while reading or executing request {e.Message} from {e.Source}", "error",
                e);
            throw e;
        }

        return transactions;
    }
}