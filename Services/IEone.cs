using System.Data;
using GTWorldAPI.Models;
using Oracle.ManagedDataAccess.Client;

namespace GTWorldAPI.Services; 

public interface IEone {
    Task<IEnumerable<object>>  GetMOMOTransactions(string number);
    Task<Profile> GetProfileActualBalance(string number);
    Task<ProfileOperation> ProcessMobilePayment(string number, string? amount, string? type, string account = "", string remarks = "");
    int GetForDeviceOnly(string deviceid, string userid, bool ISGTWorld = false);
    public DataTable GetAllAccounts_login(string userid);
    public string SelectUsersBvn(string userid);
    public string SelectAllowedTrans(string ledger);
    public int GetTokenResetIndicator(long pUserID);
    public string ConfirmUserStatus(string userid);
    public string StatusResult(string xml);
    public void ResetTryCount(string userid);
    public void SendLoginMail(string uid);
    public void PasswordTries(string userid);
    public Task<object> GetTransactionDetails(string transId);
    public Task<List<Beneficiary>> GetSavedBeneficiaries(string customer);
    public Task<Profile> GetInternalAccountFromMapped(string mappedAccount);
    public Task<List<BanksData>> GetCommercialBanks();
    public Task<Transaction> Transact(Transaction transaction);
}