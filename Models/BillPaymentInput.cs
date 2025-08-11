namespace GTW.API.Model;

public record BillPaymentInput(
    string ServiceCode,
    string Reference,
    string Account,
    double Amount
);