using Finance.Common.Domain;

namespace Finance.Modules.Taxonomy.Domain.Categories;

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
        CategoryType type,
        Guid? parentId,
        string? icon,
        string? color,
        int sortOrder,
        int groupOrder,
        bool isSystem,
        bool isArchived,
        DateTime createdAtUtc,
        DateTime? updatedAtUtc)
    {
        Id = id;
        TenantId = tenantId;
        Group = group;
        Name = name;
        Type = type;
        ParentId = parentId;
        Icon = icon;
        Color = color;
        SortOrder = sortOrder;
        GroupOrder = groupOrder;
        IsSystem = isSystem;
        IsArchived = isArchived;
        CreatedAtUtc = createdAtUtc;
        UpdatedAtUtc = updatedAtUtc;
    }

    public Guid Id { get; private set; }

    public Guid TenantId { get; private set; }

    public string Group { get; private set; } = string.Empty;

    public string Name { get; private set; } = string.Empty;

    public CategoryType Type { get; private set; }

    public Guid? ParentId { get; private set; }

    public string? Icon { get; private set; }

    public string? Color { get; private set; }

    public int SortOrder { get; private set; }

    public int GroupOrder { get; private set; }

    public bool IsSystem { get; private set; }

    public bool IsArchived { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime? UpdatedAtUtc { get; private set; }

    public static Category CreateSystem(Guid tenantId, string group, string name, CategoryType type)
    {
        return new Category(
            Guid.NewGuid(),
            tenantId,
            group,
            name,
            type,
            null,
            null,
            null,
            0,
            0,
            true,
            false,
            DateTime.UtcNow,
            null);
    }

    public static Category CreateCustom(Guid tenantId, string group, string name, CategoryType type)
    {
        return new Category(
            Guid.NewGuid(),
            tenantId,
            group,
            name,
            type,
            null,
            null,
            null,
            0,
            0,
            false,
            false,
            DateTime.UtcNow,
            null);
    }

    public void Update(string group, string name, CategoryType type)
    {
        if (IsSystem)
        {
            throw new InvalidOperationException("Cannot rename or update a system category");
        }

        Group = group;
        Name = name;
        Type = type;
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
