using Finance.Common.Domain;

namespace Finance.Modules.Pockets.Domain.Pockets;

/// <summary>Metadata de cofrinho (pocket). O saldo real fica na Account tipo Pocket no Cash.</summary>
public sealed class Pocket : Entity, ITenantEntity
{
    private Pocket()
    {
    }

    private Pocket(
        Guid id,
        Guid tenantId,
        Guid ledgerId,
        Guid accountId,
        string name,
        string? description,
        string? color,
        string? icon,
        decimal? targetAmount,
        DateOnly? targetDate,
        bool isActive,
        bool isArchived)
    {
        Id = id;
        TenantId = tenantId;
        LedgerId = ledgerId;
        AccountId = accountId;
        Name = name;
        Description = description;
        Color = color;
        Icon = icon;
        TargetAmount = targetAmount;
        TargetDate = targetDate;
        IsActive = isActive;
        IsArchived = isArchived;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }
    public Guid TenantId { get; private set; }
    public Guid LedgerId { get; private set; }
    public Guid AccountId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public string? Color { get; private set; }
    public string? Icon { get; private set; }
    public decimal? TargetAmount { get; private set; }
    public DateOnly? TargetDate { get; private set; }
    public bool IsActive { get; private set; }
    public bool IsArchived { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? UpdatedAtUtc { get; private set; }

    public static Pocket Create(
        Guid tenantId,
        Guid ledgerId,
        Guid accountId,
        string name,
        string? description = null,
        string? color = null,
        string? icon = null,
        decimal? targetAmount = null,
        DateOnly? targetDate = null)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Pocket name is required", nameof(name));
        }

        return new Pocket(
            Guid.NewGuid(),
            tenantId,
            ledgerId,
            accountId,
            name.Trim(),
            description?.Trim(),
            color?.Trim(),
            icon?.Trim(),
            targetAmount,
            targetDate,
            true,
            false);
    }

    public void Update(string? name, string? description, string? color, string? icon, decimal? targetAmount, DateOnly? targetDate)
    {
        if (name is not null)
        {
            Name = name.Trim();
        }

        if (description is not null)
        {
            Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        }

        if (color is not null)
        {
            Color = string.IsNullOrWhiteSpace(color) ? null : color.Trim();
        }

        if (icon is not null)
        {
            Icon = string.IsNullOrWhiteSpace(icon) ? null : icon.Trim();
        }

        if (targetAmount.HasValue)
        {
            TargetAmount = targetAmount;
        }

        if (targetDate.HasValue)
        {
            TargetDate = targetDate;
        }

        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Archive()
    {
        IsArchived = true;
        UpdatedAtUtc = DateTime.UtcNow;
    }
}
