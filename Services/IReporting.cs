using GTWorldAPI.Models;

namespace GTWorldAPI.Services; 

public interface IReporting {
    Task<StatementProfile> MonthlyTransactionFetch(string account);
    Task<GenericStatement> RetrieveStatementByDates(string account, string from, string to);
}