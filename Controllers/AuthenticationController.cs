using System.Net;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using GTWorldAPI.Models;
using GTWorldAPI.Services;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Serilog;

namespace appWS.Controllers; 

[ApiController]
[Route("[controller]/[action]")]
[EnableCors]
public class AuthenticationController: ControllerBase {

    private readonly ILogger<AuthenticationController> Logger;
    private readonly IAuthentication _authentication;
    private readonly IEone eone;

    public AuthenticationController(ILogger<AuthenticationController> logger, IAuthentication auth, IEone e) {
        Logger = logger;
        _authentication = auth;
        eone = e;
    }

    [HttpPost]
    [ActionName("login")]
    public Task<IActionResult> LoginWithToken([FromBody] LoginObject obj) {
        Logger.LogInformation("Received call");
        if (!ModelState.IsValid) {
            var errorList = (from item in ModelState.Values
                from error in item.Errors
                select error.ErrorMessage)
                .ToArray();
            return Task.FromResult<IActionResult>(BadRequest(JsonConvert
                .SerializeObject(errorList, typeof(string[]), Formatting.None, null)
                .Replace("[", "")
                .Replace("]", "")
                .Replace("\"", "")));
        }

        var response = _authentication.LoginWithToken(obj);
        return Task.FromResult<IActionResult>(response == null ? 
            BadRequest(AuthenticationService.Message + " : " + AuthenticationService.Code) : 
            Ok(response));
    }

    [HttpPost]
    [ActionName("enc-login")]
    public async Task<IActionResult> LoginEncrypted([FromBody] EncryptedLoginData creds) {
        /*var rsa = new RSACryptoServiceProvider(2048); // or another key size
        var publicKey = rsa.ExportRSAPublicKey();
        var privateKey = rsa.ExportRSAPrivateKey();

        return Ok(new {
            publicKey = publicKey,
            privateKey = privateKey
        });*/
        var privateKey = Convert.FromBase64String(
            "MIIEowIBAAKCAQEAkLPhwYX+nRQqzNzZQ1Ly4veZJtyYinhnCm0WJriT7FcZ2BGCdq0OukfLdKd6Wa9QoVxY9865NKPYelfNm8ARyy7Pb+snOPLFa44TovUVFcu1TDmpd2T635Ftz1KsPqTDGXrHeGyfFQS2JKc1TDc/BkpyLqB7q+Ku7h1DuV9yfT7v3fOOJQ+qvzTw2SXxkMGR8b3nSAXd3qc2+xuf6ZFIsO9zTQiOLmqNvg91RErNqLcM3CYg4a8OYvDdogiMvB2i4Un0Q7H5V04nptdRIQm2vgZidL28MZFdF168AXmhnf0onzrQAPEB5haOUvo/1XOV7ooonikumJUPv49C+6C95QIDAQABAoIBAASPBjUN6aA9OxP1KTXBGTx5Rxk9qI3u48rPoPuwo521029Gg0ZbMV7rqsc5Yitiezck16YG8eLB/qyWs42NQYJAg/HSBgxPPv+icY/tX1qubj8WhKDpoisE7owHiLxN0y+sTzhwrkT/6apsnMs9OlO9E1fQtSoMcYJi6E1Lan9I6NfqN192LeMNUSA8KqH92uE9V8IbHzLRDIEhY8UOGNfcRQV1yEaV53V3Cuic837gl7BmrMIEsWJTNfOZS9Y+cw7BkF7NwC4teQdKdLZZO++DDjuS4xoiissxbUaPWJhPXccrbiQxLN8Q62UaTW2adKisqL+OtgKxb2WYh3ue0ckCgYEAxdm0c4Q/LfGhuS4RHRvQcMJ7n5J+4i6xf+tKUYz4aFyoxG+IE74QPaMaeSGttJuvyeG74/bONhGy3i23+4WkcaDta9oTu8QkEz7byj/lHI/0fI5zaQQ+UFszqlHl9Ox/jGwTBqMjC+wbfsJT6oItTXY/jMSLQGvu5lRecb4d+6sCgYEAuztVGO6nUhSDkpFhBKDbXU75FZo5Caoklc9a/WG9GCFibizr+EkREfCnu8kG49a1mviiTbG+x73d/pwq8abwZJl5p7IDiwlpfwbBQDACA893RYrk5i+u2m1yrYC2vqxe2XeyVB4obNAD2Svsh23n2iSkCVk6tWC2GqjyhdXRHK8CgYEAj4Zsp1gKVRPyk9ldRNaGkSYkdA/bx8zDqt5PHXW8RkjhjQ6zkk7QjUYi0DikQF6oWTVODgNeeE7CiPZ1fxrlviBV22Vp505UNTnmS4OqetvbKfhUtJwFcFmY0zdyMAjYRk+oRapWpDF1iLEEGxywLH9Zfo6dze/+cExH7w9RxN0CgYB4GQju4zakqc/z1hj7VQshASU5PCHWFzM8fTOKUIVw0wlGTr5WFthCP7H3/GzU/Makz1OcrqUHjry1MwtA0qpkfSXR8ZfgOXtYJccUGzdPpmaFTyCgnnl0Vrw2mted2wdES0kyN94KXiv5w/kGrfMItHQcIwZLjeuBkllui8aEtQKBgAGGiaeSdoyK74IODNceP0e4NUyzKgHdNxvcAKmw7Db8q1NttIulqFXamADz4RCrB+ForLn10wePx/cH5fOUZD54rB07DDyOkia22DU3EJ9fwQSxaY34x3aGGAPPxUwy5TOTahVT049p0XHeEZG3hXr/Leiq0QHarRUZduejs55u");
        var base64EncryptedCredentials = creds.DataByte;
        var encryptedCredentials = Convert.FromBase64String(base64EncryptedCredentials);

        var rsa = new RSACryptoServiceProvider();
        rsa.ImportRSAPrivateKey(privateKey, out _);
        var decryptedCredentials = rsa.Decrypt(encryptedCredentials, false);

        var credentials = Encoding.UTF8.GetString(decryptedCredentials);
        return Ok(">>> " + credentials);
    }
}