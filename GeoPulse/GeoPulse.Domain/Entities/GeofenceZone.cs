using GeoPulse.Domain.Common;

namespace GeoPulse.Domain.Entities;

public class GeofenceZone : BaseEntity
{
    public string Name { get; private set; } = default!;
    public Guid OwnerUserId { get; private set; }

    // The shape of the drawn zone, stored as GeoJSON text for now
    public string GeoJsonPolygon { get; private set; } = default!;
    public bool IsActive { get; private set; } = true;

    private readonly List<AlertRule> _alertRules = new();
    public IReadOnlyCollection<AlertRule> AlertRules => _alertRules.AsReadOnly();

    private GeofenceZone() { } // EF Core needs this empty constructor - ignore it, don't call it yourself

    public GeofenceZone(string name, Guid ownerUserId, string geoJsonPolygon)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Zone name is required.", nameof(name));

        Name = name;
        OwnerUserId = ownerUserId;
        GeoJsonPolygon = geoJsonPolygon;
    }

    public void AttachAlertRule(AlertRule rule)
    {
        _alertRules.Add(rule);
        Touch();
    }

    public void Deactivate()
    {
        IsActive = false;
        Touch();
    }
}