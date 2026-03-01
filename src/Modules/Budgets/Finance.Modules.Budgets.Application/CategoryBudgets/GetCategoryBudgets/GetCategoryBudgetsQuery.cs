using Finance.Common.Application.Messaging;

namespace Finance.Modules.Budgets.Application.CategoryBudgets.GetCategoryBudgets;

public sealed record GetCategoryBudgetsQuery(
    int Year,
    int Month,
    Guid? LedgerId) : IQuery<IReadOnlyList<CategoryBudgetDto>>;

public sealed record CategoryBudgetDto(
    Guid Id,
    Guid? LedgerId,
    Guid CategoryId,
    decimal Amount,
    string CurrencyCode,
    string? Notes,
    int Year,
    int Month);
