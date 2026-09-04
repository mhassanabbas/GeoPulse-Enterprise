using GeoPulse.Application.Common.Interfaces;
using GeoPulse.Domain.Entities;
using MediatR;

namespace GeoPulse.Application.GeofenceZones.Commands.CreateGeofenceZone;

public class CreateGeofenceZoneHandler : IRequestHandler<CreateGeofenceZoneCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    public CreateGeofenceZoneHandler(IApplicationDbContext context) => _context = context;

    public async Task<Guid> Handle(CreateGeofenceZoneCommand request, CancellationToken cancellationToken)
    {
        var zone = new GeofenceZone(request.Name, request.OwnerUserId, request.GeoJsonPolygon);

        _context.GeofenceZones.Add(zone);
        await _context.SaveChangesAsync(cancellationToken);

        return zone.Id;
    }
}