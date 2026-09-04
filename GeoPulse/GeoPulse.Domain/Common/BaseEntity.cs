namespace GeoPulse.Domain.Common;

using System.ComponentModel.DataAnnotations.Schema;
public abstract class BaseEntity
{
    public Guid Id { get; protected set; } = Guid.NewGuid();
    public DateTime CreatedAtUtc { get; protected set; } = DateTime.UtcNow;
    public DateTime? ModifiedAtUtc { get; protected set; }

    private readonly List<BaseDomainEvent> _domainEvents = new();

    [NotMapped]
    public IReadOnlyCollection<BaseDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    protected void AddDomainEvent(BaseDomainEvent domainEvent) => _domainEvents.Add(domainEvent);
    public void ClearDomainEvents() => _domainEvents.Clear();
    protected void Touch() => ModifiedAtUtc = DateTime.UtcNow;
}

public abstract class BaseDomainEvent
{
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}