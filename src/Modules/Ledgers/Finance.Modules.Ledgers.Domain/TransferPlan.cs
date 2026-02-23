using Finance.Common.Domain;
using Finance.Modules.Ledgers.Domain.TransferPlans;

namespace Finance.Modules.Ledgers.Domain;

public sealed class TransferPlan : Entity, ITenantEntity
{
    private TransferPlan()
    {
    }

    private TransferPlan(
        Guid id,
        Guid tenantId,
        Guid fromLedgerId,
        Guid toLedgerId,
        string ruleType,
        int dayOfMonth,
        string amountType,
        decimal fixedAmount,
        string transferKind,
        bool isEnabled)
    {
        Id = id;
        TenantId = tenantId;
        FromLedgerId = fromLedgerId;
        ToLedgerId = toLedgerId;
        RuleType = ruleType;
        DayOfMonth = dayOfMonth;
        AmountType = amountType;
        FixedAmount = fixedAmount;
        TransferKind = transferKind;
        IsEnabled = isEnabled;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid TenantId { get; private set; }

    public Guid FromLedgerId { get; private set; }

    public Guid ToLedgerId { get; private set; }

    public string RuleType { get; private set; } = string.Empty;

    public int DayOfMonth { get; private set; }

    public string AmountType { get; private set; } = string.Empty;

    public decimal FixedAmount { get; private set; }

    public string TransferKind { get; private set; } = string.Empty;

    public bool IsEnabled { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public static TransferPlan Create(
        Guid tenantId,
        Guid fromLedgerId,
        Guid toLedgerId,
        string ruleType,
        int dayOfMonth,
        string amountType,
        decimal fixedAmount,
        string transferKind,
        bool isEnabled = true)
    {
        return new TransferPlan(
            Guid.NewGuid(),
            tenantId,
            fromLedgerId,
            toLedgerId,
            ruleType,
            dayOfMonth,
            amountType,
            fixedAmount,
            transferKind,
            isEnabled);
    }

    public void Update(
        int? dayOfMonth = null,
        string? amountType = null,
        decimal? fixedAmount = null,
        bool? isEnabled = null)
    {
        if (dayOfMonth.HasValue)
        {
            DayOfMonth = dayOfMonth.Value;
        }

        if (amountType is not null)
        {
            AmountType = amountType;
        }

        if (fixedAmount.HasValue)
        {
            FixedAmount = fixedAmount.Value;
        }

        if (isEnabled.HasValue)
        {
            IsEnabled = isEnabled.Value;
        }
    }

    public void RaiseUpdated(Guid initiatorUserId)
    {
        Raise(new TransferPlanUpdatedDomainEvent(this, initiatorUserId));
    }

    public void PrepareForDeletion(Guid initiatorUserId)
    {
        Raise(new TransferPlanDeletedDomainEvent(this, initiatorUserId));
    }
}
