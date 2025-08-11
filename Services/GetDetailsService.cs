using GTW.API.Model;
using Microsoft.Extensions.Options;
using System.Net;

namespace GTW.API.Service;

public class GetDetailsService
{
    private readonly HttpClient _httpClient;
    private readonly VasUrl _vasUrl;

    public GetDetailsService(HttpClient httpClient, IOptions<VasUrl> vasOptions)
    {
        _httpClient = httpClient;
        _vasUrl = vasOptions.Value;
    }

    public async Task<BillsDetails?> GetBillDetailsAsync(string serviceCode, string reference)
    {
        var relativeUrl = $"details?service={serviceCode}&doc={reference}";
        var fullUrl = _httpClient.BaseAddress != null ? new Uri(_httpClient.BaseAddress, relativeUrl).ToString() : relativeUrl;
        Console.WriteLine($"[GetDetailsService] About to call: {fullUrl}");

        try
        {
            var response = await _httpClient.GetAsync(relativeUrl);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<BillsDetails>();
            }
            else if (response.StatusCode == HttpStatusCode.NotFound)
            {
                var error = await response.Content.ReadFromJsonAsync<BillsErrorHandler>();
                Console.WriteLine($"404 from external API: {error?.Message}");
                return null; // Controller will handle the NotFound result
            }
            else
            {
                var content = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Unexpected status: {response.StatusCode}, content: {content}");
                return null;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Exception: {ex.Message}");
            return null;
        }
    }
}