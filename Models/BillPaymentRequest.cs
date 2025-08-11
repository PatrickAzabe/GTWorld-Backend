namespace GTW.API.Model;

public record BillPaymentRequest(
    String serviceCode,
    String reference,
    String transactionId,
    String account,
    double amount,
    String channel
) {}
