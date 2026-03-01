using Finance.Common.Domain;

namespace Finance.Modules.Cash.Domain.Recurring;

/// <summary>
/// Placeholder entity for cash_recurring schema. Fase 3 minimal stub.
/// </summary>
public sealed class RecurringRule : Entity, ITenantEntity
{
    private RecurringRule()
    {
    }

    private RecurringRule(Guid id, Guid tenantId)
    {
        Id = id;
        TenantId = tenantId;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid TenantId { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public static RecurringRule Create(Guid tenantId)
    {
        return new RecurringRule(Guid.NewGuid(), tenantId);
    }
}
