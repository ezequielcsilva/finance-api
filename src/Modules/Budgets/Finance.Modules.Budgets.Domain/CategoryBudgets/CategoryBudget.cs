using Finance.Common.Domain;

namespace Finance.Modules.Budgets.Domain.CategoryBudgets;

/// <summary>Meta de gasto materializada para um mês específico (year/month).</summary>
public sealed class CategoryBudget : Entity, ITenantEntity
{
    private CategoryBudget()
    {
    }

    private CategoryBudget(
        Guid id,
        Guid tenantId,
        Guid? ledgerId,
        Guid categoryId,
        int periodYear,
        int periodMonth,
        decimal amount,
        string currencyCode,
        string? notes,
        DateTime createdAtUtc,
        DateTime updatedAtUtc)
    {
        Id = id;
        TenantId = tenantId;
        LedgerId = ledgerId;
        CategoryId = categoryId;
        PeriodYear = periodYear;
        PeriodMonth = periodMonth;
        Amount = amount;
        CurrencyCode = currencyCode;
        Notes = notes;
        CreatedAtUtc = createdAtUtc;
        UpdatedAtUtc = updatedAtUtc;
    }

    public Guid Id { get; private set; }
    public Guid TenantId { get; private set; }
    public Guid? LedgerId { get; private set; }
    public Guid CategoryId { get; private set; }
    public int PeriodYear { get; private set; }
    public int PeriodMonth { get; private set; }
    public decimal Amount { get; private set; }
    public string CurrencyCode { get; private set; } = string.Empty;
    public string? Notes { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime UpdatedAtUtc { get; private set; }

    public static CategoryBudget Create(
        Guid tenantId,
        Guid? ledgerId,
        Guid categoryId,
        int periodYear,
        int periodMonth,
        decimal amount,
        string currencyCode = "BRL",
        string? notes = null)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Amount must be positive", nameof(amount));
        }

        if (periodMonth is < 1 or > 12)
        {
            throw new ArgumentException("Month must be between 1 and 12", nameof(periodMonth));
        }

        if (periodYear is < 2000 or > 2100)
        {
            throw new ArgumentException("Year must be between 2000 and 2100", nameof(periodYear));
        }

        return new CategoryBudget(
            Guid.NewGuid(),
            tenantId,
            ledgerId,
            categoryId,
            periodYear,
            periodMonth,
            amount,
            currencyCode,
            notes?.Trim(),
            DateTime.UtcNow,
            DateTime.UtcNow);
    }

    public void Update(decimal amount, string? notes)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Amount must be positive", nameof(amount));
        }

        Amount = amount;
        Notes = notes?.Trim();
        UpdatedAtUtc = DateTime.UtcNow;
    }
}
