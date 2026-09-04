using Microsoft.AspNetCore.SignalR;

namespace GeoPulse.API.Hubs;

public class AlertsHub : Hub
{
    // Called by the frontend when a user starts viewing a specific zone,
    // so they only receive alerts relevant to that zone
    public async Task JoinZoneGroup(string zoneId) =>
        await Groups.AddToGroupAsync(Context.ConnectionId, zoneId);

    public async Task LeaveZoneGroup(string zoneId) =>
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, zoneId);
}