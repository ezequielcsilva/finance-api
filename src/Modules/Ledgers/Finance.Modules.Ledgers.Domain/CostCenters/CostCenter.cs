using Finance.Common.Domain;

namespace Finance.Modules.Ledgers.Domain.CostCenters;

public sealed class CostCenter : Entity, ITenantEntity
{
    private CostCenter() { }

    private CostCenter(Guid id, Guid tenantId, string name, string code, DateTime createdAtUtc)
    {
        Id = id;
        TenantId = tenantId;
        Name = name;
        Code = code;
        CreatedAtUtc = createdAtUtc;
    }

    public Guid Id { get; private set; }
    public Guid TenantId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Code { get; private set; } = string.Empty;
    public DateTime CreatedAtUtc { get; private set; }

    public static CostCenter Create(Guid tenantId, string name, string code)
    {
        return new CostCenter(Guid.NewGuid(), tenantId, name, code, DateTime.UtcNow);
    }

    public void Update(string name, string code)
    {
        Name = name;
        Code = code;
    }
}
