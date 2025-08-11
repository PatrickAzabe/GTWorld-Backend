using System.Data;
using Oracle.ManagedDataAccess.Client;

namespace GTWorldAPI.Services; 

public class Posting: IPosting {
    private readonly IConfiguration config;
    private readonly ILogger<Posting> Log;
    private readonly string ORA;
    private readonly string PROCEDURE = "GTBPBSC0_FULL";
    

    public Posting(IConfiguration configuration, ILogger<Posting> log) {
        config = configuration;
        ORA = config.GetConnectionString("OracleTest");
        Log = log;
    }
    public async Task<string> MakeTransaction(string credit, string debit, string code, string remarks, double amount) {
        var returnStatus = string.Empty;
        var connection = new OracleConnection(ORA);
        var command = new OracleCommand {
            Connection = connection,
            CommandText = PROCEDURE,
            CommandType = CommandType.StoredProcedure
        };
        
        command.Parameters.Add("INP_ACCT_FROM", OracleDbType.Varchar2, 21).Value = debit.Trim();
        command.Parameters.Add("INP_ACCT_TO", OracleDbType.Varchar2, 21).Value = credit.Trim();
        command.Parameters.Add("INP_TRA_AMT", OracleDbType.Int32 , 15).Value = amount;
        command.Parameters.Add("INP_EXPL_CODE", OracleDbType.Int32 , 15).Value = code;
        command.Parameters.Add("INP_REMARKS", OracleDbType.Varchar2, 200).Value = remarks;
        command.Parameters.Add("INP_RQST_CODE", OracleDbType.Varchar2, 15).Value = "32";
        command.Parameters.Add("OUT_RETURN_STATUS", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;

        try {
            if (connection.State == ConnectionState.Closed)
                await connection.OpenAsync();
            }
        catch (Exception e) {
            Log.LogError($"An error occurred while opening the connection to Oracle Database -> {e.Message}");
            return "@ERRCON";
        }

        try {
            await command.ExecuteNonQueryAsync();
            returnStatus = command.Parameters["OUT_RETURN_STATUS"].Value.ToString();
        }
        catch (Exception e) {
            Log.LogError($"An error occurred while executing the query -> {e.Message}");
            return "@ERRCOM";
        }

        connection.CloseAsync();
        return returnStatus;
    }

    public Task<string> MakeTransaction(string credit, string debit, string code, string remarks, DateTime postOn, double amount) {
        throw new NotImplementedException();
    }
}