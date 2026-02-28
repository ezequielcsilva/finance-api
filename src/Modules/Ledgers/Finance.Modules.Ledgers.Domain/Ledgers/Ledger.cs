using Finance.Common.Domain;

namespace Finance.Modules.Ledgers.Domain.Ledgers;

public sealed class Ledger : Entity, ITenantEntity
{
    private Ledger()
    {
    }

    private Ledger(Guid id, Guid tenantId, LedgerType type, string name)
    {
        Id = id;
        TenantId = tenantId;
        Type = type;
        Name = name;
        CreatedAtUtc = DateTime.UtcNow;
        Raise(new LedgerCreatedDomainEvent(tenantId, id, name, type));
    }

    public Guid Id { get; private set; }

    public Guid TenantId { get; private set; }

    public LedgerType Type { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public DateTime CreatedAtUtc { get; private set; }

    public static Ledger Create(Guid tenantId, LedgerType type, string name)
    {
        return new Ledger(Guid.NewGuid(), tenantId, type, name);
    }

    public void UpdateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Ledger name is required", nameof(name));
        }

        Name = name.Trim();
    }

    public void RaiseUpdated(Guid initiatorUserId)
    {
        Raise(new LedgerUpdatedDomainEvent(TenantId, Id, Name, initiatorUserId));
    }

    public void PrepareForDeletion(Guid initiatorUserId)
    {
        Raise(new LedgerDeletedDomainEvent(TenantId, Id, Name, initiatorUserId));
    }
}
