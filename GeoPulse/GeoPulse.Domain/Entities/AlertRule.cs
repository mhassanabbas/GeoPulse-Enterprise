using GeoPulse.Domain.Common;
using GeoPulse.Domain.Enums;

namespace GeoPulse.Domain.Entities;

public class AlertRule : BaseEntity
{
    public Guid GeofenceZoneId { get; private set; }
    public string MetricName { get; private set; } = default!; // e.g. "wind_speed_kmh", "precip_mm"
    public double ThresholdValue { get; private set; }
    public ComparisonOperator Operator { get; private set; }
    public AlertSeverity Severity { get; private set; }

    private AlertRule() { }

    public AlertRule(Guid geofenceZoneId, string metricName, double thresholdValue,
        ComparisonOperator op, AlertSeverity severity)
    {
        GeofenceZoneId = geofenceZoneId;
        MetricName = metricName;
        ThresholdValue = thresholdValue;
        Operator = op;
        Severity = severity;
    }

    public bool IsBreached(double currentValue) => Operator switch
    {
        ComparisonOperator.GreaterThan => currentValue > ThresholdValue,
        ComparisonOperator.LessThan => currentValue < ThresholdValue,
        ComparisonOperator.EqualTo => Math.Abs(currentValue - ThresholdValue) < 0.0001,
        _ => false
    };
}

public enum ComparisonOperator { GreaterThan, LessThan, EqualTo }