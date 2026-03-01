using Finance.Common.Domain;
using Finance.Modules.Budgets.Domain;

namespace Finance.Modules.Budgets.Domain.BudgetTemplates;

/// <summary>Regra de recorrência (mensal/anual) para replicar budgets.</summary>
public sealed class BudgetTemplate : Entity, ITenantEntity
{
    private BudgetTemplate()
    {
    }

    private BudgetTemplate(
        Guid id,
        Guid tenantId,
        Guid? ledgerId,
        Guid categoryId,
        decimal amount,
        string currencyCode,
        RecurrenceType recurrenceType,
        int startYear,
        int startMonth,
        int? endYear,
        int? endMonth,
        bool isActive,
        DateTime createdAtUtc,
        DateTime updatedAtUtc)
    {
        Id = id;
        TenantId = tenantId;
        LedgerId = ledgerId;
        CategoryId = categoryId;
        Amount = amount;
        CurrencyCode = currencyCode;
        RecurrenceType = recurrenceType;
        StartYear = startYear;
        StartMonth = startMonth;
        EndYear = endYear;
        EndMonth = endMonth;
        IsActive = isActive;
        CreatedAtUtc = createdAtUtc;
        UpdatedAtUtc = updatedAtUtc;
    }

    public Guid Id { get; private set; }
    public Guid TenantId { get; private set; }
    public Guid? LedgerId { get; private set; }
    public Guid CategoryId { get; private set; }
    public decimal Amount { get; private set; }
    public string CurrencyCode { get; private set; } = string.Empty;
    public RecurrenceType RecurrenceType { get; private set; }
    public int StartYear { get; private set; }
    public int StartMonth { get; private set; }
    public int? EndYear { get; private set; }
    public int? EndMonth { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime UpdatedAtUtc { get; private set; }

    public static BudgetTemplate Create(
        Guid tenantId,
        Guid? ledgerId,
        Guid categoryId,
        decimal amount,
        string currencyCode,
        RecurrenceType recurrenceType,
        int startYear,
        int startMonth,
        int? endYear = null,
        int? endMonth = null,
        bool isActive = true)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Amount must be positive", nameof(amount));
        }

        if (startMonth is < 1 or > 12)
        {
            throw new ArgumentException("StartMonth must be between 1 and 12", nameof(startMonth));
        }

        if (endMonth.HasValue && endMonth.Value is < 1 or > 12)
        {
            throw new ArgumentException("EndMonth must be between 1 and 12", nameof(endMonth));
        }

        return new BudgetTemplate(
            Guid.NewGuid(),
            tenantId,
            ledgerId,
            categoryId,
            amount,
            currencyCode,
            recurrenceType,
            startYear,
            startMonth,
            endYear,
            endMonth,
            isActive,
            DateTime.UtcNow,
            DateTime.UtcNow);
    }

    public void Activate()
    {
        IsActive = true;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAtUtc = DateTime.UtcNow;
    }
}
