using Finance.Common.Domain;

namespace Finance.Modules.Taxonomy.Domain.Tags;

/// <summary>Tag do catálogo do tenant. Usada em transações (cash.transactions.tags como string).</summary>
public sealed class Tag : Entity, ITenantEntity
{
    private Tag()
    {
    }

    private Tag(Guid id, Guid tenantId, string name, DateTime createdAtUtc)
    {
        Id = id;
        TenantId = tenantId;
        Name = name;
        CreatedAtUtc = createdAtUtc;
    }

    public Guid Id { get; private set; }

    public Guid TenantId { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public DateTime CreatedAtUtc { get; private set; }

    public static Tag Create(Guid tenantId, string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Tag name is required", nameof(name));
        }

        return new Tag(Guid.NewGuid(), tenantId, name.Trim(), DateTime.UtcNow);
    }

    public void UpdateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Tag name is required", nameof(name));
        }

        Name = name.Trim();
    }
}
