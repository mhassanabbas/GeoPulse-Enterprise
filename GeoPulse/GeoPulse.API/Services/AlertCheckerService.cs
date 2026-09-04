using System.Text.Json;
using GeoPulse.API.Hubs;
using GeoPulse.Infrastructure.Persistence;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace GeoPulse.API.Services;

// Runs forever in the background, checking every saved zone's alert rules
// against real weather data, and pushing a live alert when one is broken.
public class AlertCheckerService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<AlertCheckerService> _logger;
    private static readonly TimeSpan CheckInterval = TimeSpan.FromSeconds(30);

    public AlertCheckerService(IServiceScopeFactory scopeFactory, ILogger<AlertCheckerService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await CheckAllZonesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Alert check failed");
            }

            await Task.Delay(CheckInterval, stoppingToken);
        }
    }

    private async Task CheckAllZonesAsync()
    {
        // BackgroundService lives for the whole app's life, so we create a fresh
        // "scope" each time to safely borrow the database and other services.
        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var weatherClient = scope.ServiceProvider.GetRequiredService<WeatherServiceClient>();
        var hubContext = scope.ServiceProvider.GetRequiredService<IHubContext<AlertsHub>>();

        var zones = await db.GeofenceZones.Where(z => z.IsActive).ToListAsync();
        var allRules = await db.AlertRules.ToListAsync();

        foreach (var zone in zones)
        {
            var rules = allRules.Where(r => r.GeofenceZoneId == zone.Id).ToList();
            if (rules.Count == 0) continue;

            var (lat, lon) = GetZoneCentroid(zone.GeoJsonPolygon);
            var weather = await weatherClient.GetEstimatedWeatherAsync(lat, lon);
            if (weather == null) continue;

            foreach (var rule in rules)
            {
                double currentValue = rule.MetricName switch
                {
                    "temperature_c" => weather.estimated_avgtemp,
                    "humidity_percent" => weather.estimated_avghum,
                    "wind_speed_kmh" => weather.estimated_avgwind,
                    _ => double.NaN
                };

                if (double.IsNaN(currentValue)) continue;

                if (rule.IsBreached(currentValue))
                {
                    await hubContext.Clients.Group(zone.Id.ToString()).SendAsync("ReceiveAlert", new
                    {
                        ZoneId = zone.Id.ToString(),
                        ZoneName = zone.Name,
                        Message = $"{rule.MetricName} is {currentValue:0.##} (rule: {rule.Operator} {rule.ThresholdValue})",
                        Severity = rule.Severity.ToString(),
                        Timestamp = DateTime.UtcNow
                    });

                    _logger.LogInformation("Alert fired for zone {ZoneName}: {Metric}", zone.Name, rule.MetricName);
                }
            }
        }
    }

    // A simple way to pick one point to check the weather at: the average
    // of every point in the drawn shape (its rough center).
    private static (double lat, double lon) GetZoneCentroid(string geoJsonPolygon)
    {
        using var doc = JsonDocument.Parse(geoJsonPolygon);
        var coordinates = doc.RootElement.GetProperty("coordinates")[0];

        double totalLat = 0, totalLon = 0;
        int count = 0;

        foreach (var point in coordinates.EnumerateArray())
        {
            totalLon += point[0].GetDouble();
            totalLat += point[1].GetDouble();
            count++;
        }

        return (totalLat / count, totalLon / count);
    }
}