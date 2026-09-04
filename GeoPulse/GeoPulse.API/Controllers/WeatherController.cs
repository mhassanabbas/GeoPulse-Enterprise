using GeoPulse.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace GeoPulse.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WeatherController : ControllerBase
{
    private readonly WeatherServiceClient _weatherServiceClient;

    public WeatherController(WeatherServiceClient weatherServiceClient)
    {
        _weatherServiceClient = weatherServiceClient;
    }

    [HttpGet("estimate")]
    public async Task<IActionResult> GetEstimate(double lat, double lon)
    {
        var result = await _weatherServiceClient.GetEstimatedWeatherAsync(lat, lon);
        return Ok(result);
    }

    [HttpGet("stations")]
    public async Task<IActionResult> GetStations()
    {
        var result = await _weatherServiceClient.GetStationsAsync();
        return Ok(result);
    }
}