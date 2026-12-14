namespace Be.Vlaanderen.Athumi.Recruitment.Domain;

/// <summary>
/// Something that happened in the domain. Stays inside this application;
/// the Application layer translates it into a message on the bus.
/// </summary>
public interface IDomainEvent;

/// <summary>
/// Base class for aggregate roots: the only entry point for changing an aggregate.
/// </summary>
public abstract class AggregateRoot
{
    private readonly List<IDomainEvent> _domainEvents = [];

    public Guid Id { get; protected set; }

    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    protected void Raise(IDomainEvent domainEvent) => _domainEvents.Add(domainEvent);

    public IReadOnlyList<IDomainEvent> DequeueDomainEvents()
    {
        var events = _domainEvents.ToList();
        _domainEvents.Clear();
        return events;
    }
}
