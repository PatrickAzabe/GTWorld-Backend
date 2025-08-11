using System.Text;
using GTWorldAPI.Models;
using GTWorldAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace appWS.Controllers; 

[ApiController]
[Route("[controller]/[action]")]
[EnableCors]
public class TransactionsController: ControllerBase {
    private readonly IEone eone;
    private readonly IGTWorldService _gtWorldService;

    public TransactionsController(IEone e, IGTWorldService gtWorldService) {
        eone = e;
        _gtWorldService = gtWorldService;
    }

    [HttpGet]
    [ActionName("GetBanks")]
    public async Task<IActionResult> GetRegisteredBanks() {
        var bankRw = await eone.GetCommercialBanks();
        var eligible = bankRw.FindAll(bank => bank.ShortName != "BNR" && bank.ShortName != "GT BANK");
        return Ok(eligible);
    }

    [HttpGet]
    [ActionName("momo")]
    [Route("mtn")]
    public async Task<IActionResult> GetMOMOTransactions([FromQuery] string number) {
        var list = await eone.GetMOMOTransactions(number);
        if (list == null) {
            return NotFound();
        }
        return Ok(list);
    }

    [HttpGet]
    [ActionName("balance")]
    public async Task<IActionResult> GetAccountBalance([FromQuery] string number) {
        var profile = await eone.GetProfileActualBalance(number);
        if (profile == null) {
            return NotFound();
        }
        return Ok(profile);
    }
    
    [HttpGet]
    [ActionName("profile")]
    public async Task<IActionResult> GetProfile([FromQuery] string number, [FromQuery] string type) {
        var profile = await eone.ProcessMobilePayment(number, string.Empty, type);
        if (profile == null) {
            return NotFound();
        }
        return Ok(profile);
    }

    [HttpGet]
    [ActionName("details")]
    public async Task<IActionResult> GetTransactionDetails([FromQuery] string transID) {
        var det = await eone.GetTransactionDetails(transID);
        if (det != null)
            return Ok(det);
        return NotFound();
    }

    [HttpPost]
    [ActionName("VerifyAccount")]
    public async Task<IActionResult> GetAccountDetails() {
        var reader = new StreamReader(Request.Body, Encoding.UTF8);
        var account = await reader.ReadToEndAsync();

        var details = await _gtWorldService.GetCBSAccountDetails(account);
        if (details == null)
            return NotFound();
        return Ok(details);
    }

    [HttpGet]
    [ActionName("GetBeneficiaries")]
    public async Task<IActionResult> GetSavedBeneficiariesByCustomer([FromQuery] string customer) {
        var beneficiaryList = eone.GetSavedBeneficiaries(customer);
        return Ok(await beneficiaryList);
    }
    
    [HttpGet]
    [ActionName("RetrieveMappedAccount")]
    public async Task<IActionResult> GetInternalAccountFromMapped([FromQuery] string account) {
        var beneficiaryList = eone.GetInternalAccountFromMapped(account);
        return Ok(await beneficiaryList);
    }

    [HttpPost]
    [ActionName("Transfer")]
    public async Task<IActionResult> PostTransaction([FromBody] Transaction transaction/*, [FromHeader] string token*/) {
        if (transaction.Type is "417") {
            var pushPullResponse = await eone.ProcessMobilePayment(transaction.Credit, 
                transaction.Amount.ToString(), "D", transaction.Debit, transaction.Remarks);
        
            return Ok(pushPullResponse);
        }
        
        var response = await eone.Transact(transaction);
        if (response.Status != "SUCCESSFUL") {
            return BadRequest(transaction);
        }
        
        return Ok(transaction);
    }
}