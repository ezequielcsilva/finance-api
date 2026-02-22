using Finance.Common.Domain;

namespace Finance.Modules.Ledgers.Domain;

/// <summary>
/// Planejamento por categoria (ano/mês). Scaffold-only (sem regras completas nesta entrega).
/// </summary>
public sealed class CategoryBudget : Entity, ITenantEntity
{
    private CategoryBudget()
    {
    }

    private CategoryBudget(
        Guid id,
        Guid tenantId,
        Guid categoryId,
        int year,
        int month,
        decimal amountPlanned,
        DateTime createdAtUtc)
    {
        Id = id;
        TenantId = tenantId;
        CategoryId = categoryId;
        Year = year;
        Month = month;
        AmountPlanned = amountPlanned;
        CreatedAtUtc = createdAtUtc;
    }

    public Guid Id { get; private set; }

    public Guid TenantId { get; private set; }

    public Guid CategoryId { get; private set; }

    public int Year { get; private set; }

    public int Month { get; private set; }

    public decimal AmountPlanned { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public static CategoryBudget Create(Guid tenantId, Guid categoryId, int year, int month, decimal amountPlanned)
    {
        return new CategoryBudget(
            Guid.NewGuid(),
            tenantId,
            categoryId,
            year,
            month,
            amountPlanned,
            DateTime.UtcNow);
    }

    public void UpdateAmount(decimal amountPlanned)
    {
        AmountPlanned = amountPlanned;
    }
}
