using MediatR;

namespace GeoPulse.Application.GeofenceZones.Commands.CreateGeofenceZone;

public record CreateGeofenceZoneCommand(
    string Name,
    Guid OwnerUserId,
    string GeoJsonPolygon
) : IRequest<Guid>;