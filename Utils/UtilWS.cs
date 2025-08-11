using System.Text;
using GTWorldAPI.Models;
using Serilog;

namespace GTWorldAPI.Utils; 

public class UtilWS {
    private readonly IConfiguration config;
    private const string HOST = "172.16.16.110";
    private const string URL = $"http://{HOST}/UTLWS/Service.asmx";

    public UtilWS(IConfiguration c) {
        config = c;
    }
    
    public static async Task<string> MakeRequest(char operation, string phone, BaseTransaction? t) {
        var postURL = $"http://service:8000/GTBankAcctWallet/[OP].aspx";
        postURL = operation switch {
            'L' => postURL.Replace("[OP]", "SubscriberQuery"),
            'D' => postURL.Replace("[OP]", "AccountToWallet"),
            _ => postURL.Replace("[OP]", "SubscriberQuery")
        };
        /*var request = operation switch {
            'L' => network.ToUpper() switch {
                "MTN" => "<?xml version=\"1.0\" encoding=\"utf-8\"?>" +
                         "<soap:Envelope xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:soap=\"http://schemas.xmlsoap.org/soap/envelope/\">" +
                         "    <soap:Body>" + "        <mtnAgentGetInfo xmlns=\"http://gtbank.co.rw/\">" +
                         $"            <cusPhone>{phone}</cusPhone>" + "        </mtnAgentGetInfo>" +
                         "    </soap:Body>" + "</soap:Envelope>",

                "AIRTEL" => "<?xml version=\"1.0\" encoding=\"utf-8\"?>" +
                            "<soap:Envelope xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:soap=\"http://schemas.xmlsoap.org/soap/envelope/\">" +
                            "  <soap:Body>" + "    <tigoAgentCheckInfo xmlns=\"http://gtbank.co.rw/\">" +
                            $"      <accountholderid>{phone}</accountholderid>" +
                            "      <mm_bank_acct>211000015157650</mm_bank_acct>" + "      <amount>500</amount>" +
                            $"      <phoneInit>{phone}</phoneInit>" + "    </tigoAgentCheckInfo>" + "  </soap:Body>" +
                            "</soap:Envelope>",
                _ => string.Empty
            },
            'D' => network.ToUpper() switch {
                "MTN" => type.ToUpper() switch {
                    "MM" => "<?xml version=\"1.0\" encoding=\"utf-8\"?>" +
                            "<soap:Envelope xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:soap=\"http://schemas.xmlsoap.org/soap/envelope/\">" +
                            "  <soap:Body>" + "    <mtnAgentDeposit xmlns=\"http://gtbank.co.rw/\">" +
                            $"      <timestamp>{DateTimeOffset.Now:dd-MM-yyyy h:mm:ss tt zz}</timestamp>" +
                            $"      <amount>{t.Amount}</amount>" + $"      <receiver>{t.MSISDN}</receiver>" +
                            $"      <banktransactionid>{t.ID}</banktransactionid>" +
                            $"      <receiverfirstname>{t.FirstName}</receiverfirstname>" +
                            $"      <receiversurname>{t.LastName}</receiversurname>" +
                            $"      <message>{t.Message}</message>" + "    </mtnAgentDeposit>" + "  </soap:Body>" +
                            "</soap:Envelope>",
                    "AT" => "<?xml version=\"1.0\" encoding=\"utf-8\"?>" +
                            "<soap:Envelope xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:soap=\"http://schemas.xmlsoap.org/soap/envelope/\">" +
                            "  <soap:Body>" +
                            "    <vendL xmlns=\"http://gtbank.co.rw/\">" +
                            $"      <destMsisdn>{phone}</destMsisdn>" +
                            $"      <amount>{t.Amount}</amount>" +
                            $"      <sequence>{t.ID}</sequence>" +
                            "    </vendL>" +
                            "  </soap:Body>" +
                            "</soap:Envelope>",
                    _ => string.Empty
                },

                "AIRTEL" => type.ToUpper() switch {
                    "MM" => "<?xml version=\"1.0\" encoding=\"utf-8\"?>" +
                            "<soap:Envelope xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:soap=\"http://schemas.xmlsoap.org/soap/envelope/\">" +
                            "  <soap:Body>" + "    <tigoAgentDeposit xmlns=\"http://gtbank.co.rw/\">" +
                            $"      <accountholderid>{t.MSISDN}</accountholderid>" +
                            $"      <resource>{t.Debit}</resource>" + $"      <amount>{t.Amount}</amount>" +
                            $"      <com_amt>{t.Commission}</com_amt>" + $"      <transid>{t.ID}</transid>" +
                            $"      <phoneInit>{t.MSISDN}</phoneInit>" +
                            $"      <Acctname>{t.FirstName} {t.LastName}</Acctname>" +
                            $"      <basis_narr>{t.ID}</basis_narr>" + $"      <TransactionId>{t.ID}</TransactionId>" +
                            $"      <RequestDate>{DateTimeOffset.Now:dd/MM/yyyy}</RequestDate>" +
                            "    </tigoAgentDeposit>" + "  </soap:Body>" + "</soap:Envelope>",
                    "AT" => string.Empty,
                    _ => string.Empty
                },
                _ => string.Empty
            },
            _ => string.Empty
        };
        var client = new HttpClient();
        try {
            client.DefaultRequestHeaders.Add("SOAPAction", action);
            client.DefaultRequestHeaders.Add("Host", HOST);
            client.DefaultRequestHeaders.Add("Connection", "Keep-Alive");

            var content = new StringContent(request, Encoding.UTF8, "text/xml");
            var responseTask = client.PostAsync(URL, content);
            responseTask.Wait();
            var response = responseTask.Result.Content
                .ReadAsStringAsync().Result
                .Replace("&lt;", "<")
                .Replace("&gt;", ">")
                .Replace("&quot;", "\"")
                .Replace("&amp;", "&")
                .Replace("&apos;", "'")
                .Replace("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>", "")
                .Replace("<?xml version=\"1.0\" encoding=\"UTF - 8\" standalone=\"yes\"?>", "")
                .Replace("<?xml version=\"1.0\" encoding=\"utf-8\"?>", "");

            return response;
        }
        catch (Exception e) {
            AppLogger.Log($"An error occured in the centralized request handler: {e.Message}", "error", e);
            return string.Empty;
        }*/
        var request = operation switch {
            'L' => @$"<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>
                        <WalletInfoRequest>
                            <MobileNumber>{phone}</MobileNumber>
                            <RequestType>SubscriberQuery</RequestType>
                            <RequestDate>{DateTimeOffset.Now.ToString("yyyy-MM-dd")}</RequestDate>
                        </WalletInfoRequest>",
            'D' => @$"<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>
                        <WalletDepositRequest>
                            <TransactionId>{new Random().NextInt64(0, 99999999999).ToString()}</TransactionId>
                            <accountNumber>{t.Debit.Replace("/", "")}</accountNumber>
                            <amount>{t.Amount}</amount>
                            <receiver>{t.MSISDN}</receiver>
                            <receiverfirstname>{t.FirstName}</receiverfirstname>
                            <receiversurname>{t.LastName}</receiversurname>
                            <RequestType>DepositQuery</RequestType>
                            <RequestDate>{DateTimeOffset.Now.ToString("yyyy-MM-dd")}</RequestDate>
                        </WalletDepositRequest>",
            _ => @$"<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>
                        <WalletInfoRequest>
                            <MobileNumber>{phone}</MobileNumber>
                            <RequestType>SubscriberQuery</RequestType>
                            <RequestDate>{DateTimeOffset.Now.ToString("yyyy-MM-dd")}</RequestDate>
                        </WalletInfoRequest>"
        };

        var client = new HttpClient();
        var content = new StringContent(request, Encoding.UTF8, "application/xml");
        var httpResponse = await client.PostAsync(postURL, content);

        var responseBody = await httpResponse.Content.ReadAsStringAsync();
        Console.WriteLine($"The response ${responseBody}");
        return responseBody;
    }
}