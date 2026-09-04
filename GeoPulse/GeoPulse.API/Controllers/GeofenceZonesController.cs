using GeoPulse.Application.GeofenceZones.Commands.CreateGeofenceZone;
using GeoPulse.Domain.Entities;
using GeoPulse.Domain.Enums;
using GeoPulse.Infrastructure.Persistence;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using GeoPulse.API.Hubs;

namespace GeoPulse.API.Controllers;

public class AddAlertRuleRequest
{
    public string MetricName { get; set; } = default!;
    public double ThresholdValue { get; set; }
    public ComparisonOperator Operator { get; set; }
    public AlertSeverity Severity { get; set; }
}

[ApiController]
[Route("api/[controller]")]
public class GeofenceZonesController : ControllerBase
{
    private readonly ISender _mediator;
    private readonly IHubContext<AlertsHub> _hubContext;
    private readonly ApplicationDbContext _dbContext;

    public GeofenceZonesController(ISender mediator, IHubContext<AlertsHub> hubContext, ApplicationDbContext dbContext)
    {
        _mediator = mediator;
        _hubContext = hubContext;
        _dbContext = dbContext;
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> Create(CreateGeofenceZoneCommand command)
    {
        var id = await _mediator.Send(command);
        return CreatedAtAction(nameof(Create), new { id }, id);
    }

    // List every active zone, just the ID and name — used by the frontend
    // to know which alert groups to join when the page loads.
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var zones = await _dbContext.GeofenceZones
            .Where(z => z.IsActive)
            .Select(z => new { z.Id, z.Name })
            .ToListAsync();

        return Ok(zones);
    }

    [HttpPost("{id}/test-alert")]
    public async Task<IActionResult> SendTestAlert(string id)
    {
        await _hubContext.Clients.Group(id).SendAsync("ReceiveAlert", new
        {
            ZoneId = id,
            Message = "Test alert: threshold breached",
            Timestamp = DateTime.UtcNow
        });

        return Ok("Alert sent to group " + id);
    }

    // Attach a real rule to a zone, e.g. "temperature_c GreaterThan 35"
    [HttpPost("{id}/alert-rules")]
    public async Task<IActionResult> AddAlertRule(Guid id, [FromBody] AddAlertRuleRequest request)
    {
        var rule = new AlertRule(id, request.MetricName, request.ThresholdValue, request.Operator, request.Severity);
        _dbContext.AlertRules.Add(rule);
        await _dbContext.SaveChangesAsync();
        return Ok(new { rule.Id });
    }
}