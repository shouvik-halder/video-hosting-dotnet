namespace Project.Domain.Common;

public abstract class AggregateRoot : Entity<Guid>
{
    private readonly List<DomainEvent> _domainEvents = [];

    public IReadOnlyCollection<DomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    protected AggregateRoot()
    {

    }

    protected AggregateRoot(Guid id) : base(id)
    {

    }

    protected void AddDomainEvent(DomainEvent domainEvent)
    {
        _domainEvents.Add(domainEvent);
    }

    public void ClearAllDomainEvents()
    {
        _domainEvents.Clear();
    }
}