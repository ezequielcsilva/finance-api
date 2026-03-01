using Finance.Common.Domain;

namespace Finance.Modules.Cash.Domain.Ledgers;

public sealed class Ledger : Entity, ITenantEntity
{
    private Ledger()
    {
    }

    private Ledger(Guid id, Guid tenantId, LedgerType type, string name, Guid? businessEntityId)
    {
        Id = id;
        TenantId = tenantId;
        Type = type;
        Name = name;
        BusinessEntityId = businessEntityId;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid TenantId { get; private set; }

    public LedgerType Type { get; private set; }

    public string Name { get; private set; } = string.Empty;

    /// <summary>Obrigatório para Business, deve ser null para Personal.</summary>
    public Guid? BusinessEntityId { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public static Ledger CreatePersonal(Guid tenantId, string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Ledger name is required", nameof(name));
        }

        var id = Guid.NewGuid();
        var ledger = new Ledger(id, tenantId, LedgerType.Personal, name.Trim(), null);
        ledger.Raise(new LedgerCreatedDomainEvent(tenantId, id, name.Trim(), LedgerType.Personal));
        return ledger;
    }

    public static Ledger CreateBusiness(Guid tenantId, Guid businessEntityId, string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Ledger name is required", nameof(name));
        }

        if (businessEntityId == Guid.Empty)
        {
            throw new ArgumentException("BusinessEntityId is required for Business ledger", nameof(businessEntityId));
        }

        var id = Guid.NewGuid();
        var ledger = new Ledger(id, tenantId, LedgerType.Business, name.Trim(), businessEntityId);
        ledger.Raise(new LedgerCreatedDomainEvent(tenantId, id, name.Trim(), LedgerType.Business));
        return ledger;
    }

    /// <summary>Legacy: use CreatePersonal ou CreateBusiness.</summary>
    public static Ledger Create(Guid tenantId, LedgerType type, string name, Guid? businessEntityId = null)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Ledger name is required", nameof(name));
        }

        if (type == LedgerType.Personal && businessEntityId.HasValue)
        {
            throw new ArgumentException("Personal ledger must not have business_entity_id", nameof(businessEntityId));
        }

        if (type == LedgerType.Business && (!businessEntityId.HasValue || businessEntityId.Value == Guid.Empty))
        {
            throw new ArgumentException("Business ledger requires business_entity_id", nameof(businessEntityId));
        }

        var id = Guid.NewGuid();
        var ledger = new Ledger(id, tenantId, type, name.Trim(), businessEntityId);
        ledger.Raise(new LedgerCreatedDomainEvent(tenantId, id, name.Trim(), type));
        return ledger;
    }

    public void UpdateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Ledger name is required", nameof(name));
        }

        Name = name.Trim();
    }
}
