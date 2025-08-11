using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using GTW.API.Model;

namespace GTW.API.Service;

public class PayBillsService
{
    private readonly HttpClient _httpClient;

    public PayBillsService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<HttpResponseMessage> PayBillAsync(BillPaymentInput input)
    {
        var transactionId = GenerateTransactionId();
        const string channel = "GTWorld";

        var request = new BillPaymentRequest(
            input.ServiceCode,
            input.Reference,
            transactionId,
            input.Account,
            input.Amount,
            channel
        );

        return await _httpClient.PostAsJsonAsync("pay", request);
    }

    private static string GenerateTransactionId()
    {
        var date = DateTime.UtcNow.ToString("yyyyMMdd");
        var random = new Random().Next(100000, 999999); // generates a 6-digit number
        return $"APP{date}{random}";
    }

}