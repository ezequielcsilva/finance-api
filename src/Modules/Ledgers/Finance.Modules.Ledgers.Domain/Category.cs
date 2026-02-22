using Finance.Common.Domain;

namespace Finance.Modules.Ledgers.Domain;

public sealed class Category : Entity, ITenantEntity
{
    private Category()
    {
    }

    private Category(
        Guid id,
        Guid tenantId,
        string group,
        string name,
        bool isSystem,
        bool isArchived,
        DateTime createdAtUtc,
        DateTime? updatedAtUtc)
    {
        Id = id;
        TenantId = tenantId;
        Group = group;
        Name = name;
        IsSystem = isSystem;
        IsArchived = isArchived;
        CreatedAtUtc = createdAtUtc;
        UpdatedAtUtc = updatedAtUtc;
    }

    public Guid Id { get; private set; }

    public Guid TenantId { get; private set; }

    public string Group { get; private set; } = string.Empty;

    public string Name { get; private set; } = string.Empty;

    public bool IsSystem { get; private set; }

    public bool IsArchived { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime? UpdatedAtUtc { get; private set; }

    public static Category CreateSystem(Guid tenantId, string group, string name)
    {
        return new Category(
            Guid.NewGuid(),
            tenantId,
            group,
            name,
            true,
            false,
            DateTime.UtcNow,
            null);
    }

    public static Category CreateCustom(Guid tenantId, string group, string name)
    {
        return new Category(
            Guid.NewGuid(),
            tenantId,
            group,
            name,
            false,
            false,
            DateTime.UtcNow,
            null);
    }

    public void Update(string group, string name)
    {
        if (IsSystem)
        {
            throw new InvalidOperationException("Cannot rename or update a system category");
        }

        Group = group;
        Name = name;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Archive()
    {
        if (IsSystem)
        {
            throw new InvalidOperationException("Cannot archive a system category");
        }

        IsArchived = true;
        UpdatedAtUtc = DateTime.UtcNow;
    }
}
