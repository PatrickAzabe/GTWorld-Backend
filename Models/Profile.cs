namespace GTWorldAPI.Models; 

public class Profile {
    public Profile(string mapped) {
        MappedAccount = mapped;
    }

    public Profile() {
    }

    public string Account { get; set; }
    public string MappedAccount { get; set; }
    public string AccountName { get; set; }
    public string? AccountDescription { get; set; }
    public string AvailableBalance { get; set; }
    public string BookBalance { get; set; }
}