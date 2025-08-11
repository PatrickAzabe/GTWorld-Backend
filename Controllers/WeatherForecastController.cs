using GTWorldAPI;
using GTWorldAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace appWS.Controllers;

[ApiController]
[Route("[controller]")]
public class WeatherForecastController : ControllerBase {
    private static readonly string[] Summaries = new[] {
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    };

    private readonly ILogger<WeatherForecastController> _logger;
    private readonly IReporting reports;

    public WeatherForecastController(ILogger<WeatherForecastController> logger, IReporting reporting) {
        _logger = logger;
        reports = reporting;
    }

    [HttpGet(Name = "GetWeatherForecast")]
    public IEnumerable<WeatherForecast> Get() {
        // var txs = reports.RetrieveStatementByDates("211/232281/1/5107/0", "08 Nov 2022", "23 Nov 2022");
        return Enumerable.Range(1, 5).Select(index => new WeatherForecast {
                Date = DateTime.Now.AddDays(index),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
    }
}