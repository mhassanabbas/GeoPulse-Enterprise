using GeoPulse.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GeoPulse.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<User> Users { get; }
    DbSet<GeofenceZone> GeofenceZones { get; }
    DbSet<AlertRule> AlertRules { get; }
    DbSet<AuditLog> AuditLogs { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}