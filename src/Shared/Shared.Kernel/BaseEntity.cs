namespace Shared.Kernel;

public abstract class BaseEntity
{
    public Guid Id { get; protected init; }
    private readonly List<IDomainEvent> _domainEvents = new();
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    protected BaseEntity() => Id = Guid.Empty;
    protected BaseEntity(Guid id) => Id = id;

    protected void AddDomainEvent(IDomainEvent domainEvent) => _domainEvents.Add(domainEvent);
    public void ClearDomainEvents() => _domainEvents.Clear();
}