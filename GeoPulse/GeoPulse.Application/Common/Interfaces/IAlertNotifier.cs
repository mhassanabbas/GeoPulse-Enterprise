using GeoPulse.Domain.Enums;

namespace GeoPulse.Application.Common.Interfaces;

public interface IAlertNotifier
{
    Task PushAlertAsync(Guid zoneId, string metricName, double value,
        AlertSeverity severity, CancellationToken cancellationToken);
}