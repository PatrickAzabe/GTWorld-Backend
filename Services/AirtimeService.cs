using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using GTW.API.Model;
using GTW.API.Configuration;
using Microsoft.Extensions.Options;

namespace GTW.API.Service;

public class AirtimeService
{
    private readonly HttpClient _httpClient;
    private readonly AirtimeConfig _airtimeConfig;
    private readonly Random _random = new Random();

    public AirtimeService(HttpClient httpClient, IOptions<AirtimeConfig> airtimeConfig)
    {
        _httpClient = httpClient;
        _airtimeConfig = airtimeConfig.Value;
    }

    public async Task<AirtimeRechargeResponse> RechargeAsync(AirtimeRechargeInput input)
    {
        string reference = GenerateRandomReference();
        
        var requestBody = new
        {
            account = input.Account,
            amount = input.Amount,
            reference = reference,
            type = input.Type,
            phone = input.Phone
        };
        
        try
        {
            var endpoint = _airtimeConfig.RechargeEndpoint;
            var response = await _httpClient.PostAsJsonAsync(endpoint, requestBody);
            
            if (response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadFromJsonAsync<AirtimeRechargeResponse>();
                
                if (responseContent != null && !string.IsNullOrEmpty(responseContent.Reference))
                {
                    return new AirtimeRechargeResponse(
                        Status: "200",
                        Reference: responseContent.Reference,
                        Message: "SUCCESS"
                    );
                }
                else
                {
                    return new AirtimeRechargeResponse(
                        Status: "409",
                        Reference: "",
                        Message: "FAILED"
                    );
                }
            }
            else
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new HttpRequestException($"External API error: {response.StatusCode} - {errorContent}");
            }
        }
        catch (HttpRequestException ex)
        {
            throw new Exception($"Failed to process airtime recharge: {ex.Message}");
        }
    }

    private string GenerateRandomReference()
    {
        return _random.Next(1000000000, 2000000000).ToString();
    }
} 