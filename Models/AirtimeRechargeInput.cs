namespace GTW.API.Model;

public record AirtimeRechargeInput(
    string Account,
    string Amount,
    string Type,
    string Phone
); 