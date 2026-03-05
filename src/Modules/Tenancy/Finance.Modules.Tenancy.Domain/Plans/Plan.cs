namespace Finance.Modules.Tenancy.Domain.Plans;

/// <summary>
/// Plano de assinatura. Códigos: FREE, PF_PLUS, BUSINESS, BUSINESS_PLUS.
/// </summary>
public sealed class Plan
{
    private Plan()
    {
    }

    public Guid Id { get; private set; }
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }
    public int SortOrder { get; private set; }
    public string? StripeProductId { get; private set; }
    public string? StripePriceId { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    public PlanEntitlements? Entitlements { get; init; }

    public static Plan Create(
        Guid id,
        string code,
        string name,
        bool isActive,
        int sortOrder,
        string? stripeProductId,
        string? stripePriceId)
    {
        return new Plan
        {
            Id = id,
            Code = code,
            Name = name,
            IsActive = isActive,
            SortOrder = sortOrder,
            StripeProductId = stripeProductId,
            StripePriceId = stripePriceId,
            CreatedAtUtc = DateTime.UtcNow
        };
    }

    public void Update(string name, bool isActive)
    {
        Name = name;
        IsActive = isActive;
    }

    public void UpdateStripeIds(string? stripeProductId, string? stripePriceId)
    {
        StripeProductId = string.IsNullOrWhiteSpace(stripeProductId) ? null : stripeProductId.Trim();
        StripePriceId = string.IsNullOrWhiteSpace(stripePriceId) ? null : stripePriceId.Trim();
    }

    public void Activate() => IsActive = true;
    public void Deactivate() => IsActive = false;
}
