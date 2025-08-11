using GTWorldAPI.Services;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace appWS.Controllers; 

[ApiController]
[Route("[controller]/[action]")]
[EnableCors]
public class ReportsController: ControllerBase {
    private readonly IReporting _reporting;

    public ReportsController(IReporting reporting) {
        _reporting = reporting;
    }

    [HttpGet]
    [ActionName("MonthlyInsight")]
    public async Task<IActionResult> GetMonthlyInsights([FromQuery] string account) {
        var statementProfile = await _reporting.MonthlyTransactionFetch(account);
        return Ok(statementProfile);
    }
    
    [HttpGet]
    [ActionName("Generate")]
    public async Task<IActionResult> GeneratePersonalized([FromQuery] string account,
        [FromQuery] string from, [FromQuery] string to) {
        var transactions = await _reporting.RetrieveStatementByDates(account, from, to);
        return Ok(transactions);
    }
}