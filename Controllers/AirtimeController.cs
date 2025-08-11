using GTW.API.Model;
using GTW.API.Service;
using Microsoft.AspNetCore.Mvc;

namespace GTW.API.Controllers;

[ApiController]
[Route("api/airtime")]
public class AirtimeController : ControllerBase
{
    private readonly AirtimeService _airtimeService;

    public AirtimeController(AirtimeService airtimeService)
    {
        _airtimeService = airtimeService;
    }

    [HttpPost("recharge")]
    public async Task<IActionResult> Recharge([FromBody] AirtimeRechargeInput input)
    {
        try
        {
            var response = await _airtimeService.RechargeAsync(input);
            
            // Return appropriate HTTP status code based on the response status
            if (response.Status == "200")
            {
                // Success: External API returned a reference
                return Ok(response);
            }
            else
            {
                // Failure: External API did not return a reference
                return Conflict(response);
            }
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Internal server error", error = ex.Message });
        }
    }
} 