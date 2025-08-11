using GTW.API.Model;
using GTW.API.Service;
using Microsoft.AspNetCore.Mvc;

namespace GTW.API.Controllers;

[ApiController]
[Route("api/bills")]
public class BillsController : ControllerBase
{
    private readonly GetDetailsService _getDetailsService;
    private readonly PayBillsService _payBillsService;
    

    public BillsController(GetDetailsService getDetailsService, PayBillsService payBillsService)
    {
        _getDetailsService = getDetailsService;
        _payBillsService = payBillsService;
    }

    [HttpPost("pay")]
    public async Task<IActionResult> PayBill([FromBody] BillPaymentInput input)
    {
        var response = await _payBillsService.PayBillAsync(input);

        if (response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync();
            return Ok(new { message = "Payment successful", response = body });
        }

        var error = await response.Content.ReadAsStringAsync();
        return StatusCode((int)response.StatusCode, new { message = "Payment failed", error });
    }


    [HttpGet("details")]
    public async Task<ActionResult<BillsDetails>> GetDetails(
        [FromQuery] string serviceCode,
        [FromQuery] string reference)
    {
        var result = await _getDetailsService.GetBillDetailsAsync(serviceCode, reference);

        return result is not null
            ? Ok(result)
            : NotFound(new { message = "No bill details found", reference, serviceCode });
    }
}
