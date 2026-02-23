namespace Finance.Common.Domain;

public abstract record DomainEvent : IDomainEvent
{
    protected DomainEvent()
    {
        Id = Guid.NewGuid();
        OccurredOnUtc = DateTime.UtcNow;
    }

    public Guid Id { get; }

    public DateTime OccurredOnUtc { get; }
}

/// <summary>
/// Marca domain events que possuem identificador do usuário que iniciou a operação. Pode ser nulo em eventos disparados por jobs ou importação.
/// </summary>
public interface IInitiatorDomainEvent
{
    Guid? InitiatorUserId { get; }
}
