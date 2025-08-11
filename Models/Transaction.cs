namespace GTWorldAPI.Models; 

public class Transaction {
    public string Credit { get; set; }
    public string Debit { get; set; }
    public double Amount { get; set; }
    public string Date { get; set; }
    public string Description { get; set; }
    public string Name { get; set; }
    public string Remarks { get; set; }
    public string Time { get; set; }
    public string Status { get; set; }
    public string Type { get; set; }
    public string? MSISDN = null;
    public string? ID = DateTime.Now.Ticks.ToString();
    public string? Response = null;
    public string? Message = string.Empty;
}