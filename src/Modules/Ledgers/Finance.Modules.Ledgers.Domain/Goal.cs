using Finance.Common.Domain;
using Finance.Modules.Ledgers.Domain.Goals;

namespace Finance.Modules.Ledgers.Domain;

public sealed class Goal : Entity, ITenantEntity
{
    private Goal()
    {
    }

    private Goal(
        Guid id,
        Guid tenantId,
        Guid ledgerId,
        string name,
        decimal? targetAmount,
        decimal monthlyContribution,
        DateOnly? targetDate,
        bool isActive)
    {
        Id = id;
        TenantId = tenantId;
        LedgerId = ledgerId;
        Name = name;
        TargetAmount = targetAmount;
        MonthlyContribution = monthlyContribution;
        TargetDate = targetDate;
        IsActive = isActive;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid TenantId { get; private set; }

    public Guid LedgerId { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public decimal? TargetAmount { get; private set; }

    public decimal MonthlyContribution { get; private set; }

    public DateOnly? TargetDate { get; private set; }

    public bool IsActive { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public static Goal Create(
        Guid tenantId,
        Guid ledgerId,
        string name,
        decimal monthlyContribution,
        decimal? targetAmount = null,
        DateOnly? targetDate = null,
        bool isActive = true)
    {
        return new Goal(
            Guid.NewGuid(),
            tenantId,
            ledgerId,
            name,
            targetAmount,
            monthlyContribution,
            targetDate,
            isActive);
    }

    public void Update(
        string? name = null,
        decimal? monthlyContribution = null,
        decimal? targetAmount = null,
        DateOnly? targetDate = null,
        bool? isActive = null)
    {
        if (name is not null)
        {
            Name = name;
        }

        if (monthlyContribution.HasValue)
        {
            MonthlyContribution = monthlyContribution.Value;
        }

        if (targetAmount.HasValue)
        {
            TargetAmount = targetAmount;
        }

        if (targetDate.HasValue)
        {
            TargetDate = targetDate;
        }

        if (isActive.HasValue)
        {
            IsActive = isActive.Value;
        }
    }

    public void PrepareForDeletion(Guid initiatorUserId)
    {
        Raise(new GoalDeletedDomainEvent(this, initiatorUserId));
    }
}
