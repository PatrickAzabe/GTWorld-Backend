namespace GTWorldAPI.Models; 

public class BaseTransaction {
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? MSISDN { get; set; }
    public double Amount { get; set; }
    public string? ID { get; set; }
    public string? Message { get; set; }
    public string Debit { get; set; }
    public string Credit { get; set; }
    public double? Commission { get; set; }
    public string? Response { get; set; }
    public string? Status { get; set; }
    public string Date { get; set; }
    public string Remarks { get; set; }
}