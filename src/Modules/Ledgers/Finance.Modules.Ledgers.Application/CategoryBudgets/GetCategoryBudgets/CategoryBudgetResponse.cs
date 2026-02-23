namespace Finance.Modules.Ledgers.Application.CategoryBudgets.GetCategoryBudgets;

public sealed record CategoryBudgetResponse(
    Guid Id,
    Guid CategoryId,
    int Year,
    int Month,
    decimal AmountPlanned,
    decimal AmountSpent,
    decimal Remaining,
    decimal? PercentageUsed);
