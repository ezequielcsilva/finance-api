using Finance.Common.Domain;

namespace Finance.Modules.Tenancy.Domain.BusinessEntities;

public sealed class BusinessEntity : Entity, ITenantEntity
{
    private BusinessEntity()
    {
    }

    private BusinessEntity(Guid id, Guid tenantId, string name, string? document, bool isActive)
    {
        Id = id;
        TenantId = tenantId;
        Name = name;
        Document = document;
        IsActive = isActive;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid TenantId { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string? Document { get; private set; }

    public bool IsActive { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime? UpdatedAtUtc { get; private set; }

    public static BusinessEntity Create(Guid tenantId, string name, string? document = null)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name is required", nameof(name));
        }

        string? doc = string.IsNullOrWhiteSpace(document) ? null : document.Trim();
        return new BusinessEntity(Guid.NewGuid(), tenantId, name.Trim(), doc, isActive: true);
    }

    public void Update(string? name = null, string? document = null, bool? isActive = null)
    {
        if (name is { Length: > 0 })
        {
            Name = name.Trim();
        }

        if (document is not null)
        {
            Document = string.IsNullOrWhiteSpace(document) ? null : document.Trim();
        }

        if (isActive.HasValue)
        {
            IsActive = isActive.Value;
        }

        UpdatedAtUtc = DateTime.UtcNow;
    }
}
