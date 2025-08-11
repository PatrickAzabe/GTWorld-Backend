using GTWorldAPI.Models;

namespace GTWorldAPI.Services; 

public interface IGTWorldService {
    bool LogTransactions(
        string transType, string userId, string status, string transactionReq,
        string transactionRes, string amount= "", string secretAnswer = "", string appVersion = "");

    Task<Profile> GetCBSAccountDetails(string account);
}