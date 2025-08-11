namespace GTWorldAPI.Services; 

public interface IPosting {
    public Task<string> MakeTransaction(string credit, string debit, string code, string remarks, double amount);
    public Task<string> MakeTransaction(string credit, string debit, string code, string remarks, DateTime postOn,
        double amount);
}