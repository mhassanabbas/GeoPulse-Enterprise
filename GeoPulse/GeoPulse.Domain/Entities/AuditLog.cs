using GeoPulse.Domain.Common;

namespace GeoPulse.Domain.Entities;

public class AuditLog : BaseEntity
{
    public Guid UserId { get; private set; }
    public string Action { get; private set; } = default!;      // e.g. "CreatedZone", "DeletedRule"
    public string EntityName { get; private set; } = default!;  // e.g. "GeofenceZone"
    public string? Details { get; private set; }                // optional extra context

    private AuditLog() { }

    public AuditLog(Guid userId, string action, string entityName, string? details = null)
    {
        UserId = userId;
        Action = action;
        EntityName = entityName;
        Details = details;
    }
}